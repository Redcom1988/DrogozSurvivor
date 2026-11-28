using DrogozSurvivor.Modules;
using System.Collections.Generic;
using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozAnimationLogger : MonoBehaviour
    {
        static readonly string[] StateNames =
        {
            "Idle", "Run", "JumpPre", "Jump", "Fall", "Land", "BoosterFlight",
            "GroundAim", "FlightAim", "AscendDescend", "BonusJump", "BufferEmpty",
            "Thrust", "SalvoArm", "SalvoFull", "Death", "Intro", "Stunned",
            "Fire", "Shoot", "BoosterShoot", "Reload", "EnterReload", "FireSpit", "Salvo",
            "SalvoAlt", "SalvoLast", "Melee"
        };

        static readonly string[] AttackStateNames =
        {
            "Thrust", "SalvoArm", "SalvoFull", "Death", "Intro", "Stunned",
            "Fire", "Shoot", "BoosterShoot", "Reload", "EnterReload", "FireSpit", "Salvo",
            "SalvoAlt", "SalvoLast", "Melee"
        };

        readonly Dictionary<int, string> stateNames = new Dictionary<int, string>();
        readonly HashSet<int> attackStates = new HashSet<int>();
        Animator animator;
        CharacterBody body;
        InputBankTest input;
        string[] lastStates;
        string lastBaseClips;
        float nextAttackReport;

        void Awake()
        {
            foreach (string name in StateNames)
                stateNames[Animator.StringToHash(name)] = name;
            foreach (string name in AttackStateNames)
                attackStates.Add(Animator.StringToHash(name));

            animator = GetComponentInChildren<Animator>(true);
            body = GetComponentInParent<CharacterBody>(true);
            input = body ? body.inputBank : null;
            if (animator)
                lastStates = new string[animator.layerCount];
        }

        void LateUpdate()
        {
            if (!animator || !animator.enabled || lastStates == null || !DrogozConfig.DebugLogging.Value)
                return;
            if (!input && body)
                input = body.inputBank;

            bool changed = false;
            bool attackActive = false;
            string message = "Drogoz animation:";
            for (int i = 0; i < animator.layerCount; i++)
            {
                AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(i);
                string layerName = animator.GetLayerName(i);
                string stateKey = layerName + "=" + state.fullPathHash;
                string stateName = GetStateName(state.shortNameHash);
                message += " [" + layerName + ":" + stateName + "(" + state.fullPathHash +
                    ") t=" + state.normalizedTime.ToString("0.00") + " w=" +
                    animator.GetLayerWeight(i).ToString("0.00") + "]";
                if (lastStates[i] != stateKey)
                {
                    lastStates[i] = stateKey;
                    changed = true;
                }
                attackActive |= attackStates.Contains(state.shortNameHash);
            }

            string baseClips = GetBaseClipLog();
            if (lastBaseClips != baseClips)
            {
                lastBaseClips = baseClips;
                changed = true;
            }
            message += " BaseClips=" + baseClips;

            if (input)
            {
                Transform facingTransform = body.modelLocator && body.modelLocator.modelBaseTransform ?
                    body.modelLocator.modelBaseTransform : body.gameObject.transform;
                Vector3 localMove = facingTransform.InverseTransformDirection(input.moveVector);
                Vector3 localLook = facingTransform.InverseTransformDirection(input.aimDirection);
                message += " move=" + input.moveVector + " localMove=" + localMove +
                    " look=" + input.aimDirection + " localLook=" + localLook +
                    " facingYaw=" + facingTransform.eulerAngles.y.ToString("0.0");
            }
            if (body && body.characterMotor)
                message += " velocity=" + body.characterMotor.velocity +
                    " grounded=" + body.characterMotor.isGrounded;
            message += " MoveX=" + animator.GetFloat("MoveX") +
                " MoveY=" + animator.GetFloat("MoveY") +
                " AimX=" + animator.GetFloat("AimX") +
                " AimY=" + animator.GetFloat("AimY") +
                " Boosting=" + animator.GetBool("Boosting");

            if (changed || (attackActive && Time.unscaledTime >= nextAttackReport))
            {
                Log.Debug(message);
                if (attackActive)
                    nextAttackReport = Time.unscaledTime + 1f;
            }
        }

        string GetBaseClipLog()
        {
            AnimatorClipInfo[] clips = animator.GetCurrentAnimatorClipInfo(0);
            string text = "";
            for (int i = 0; i < clips.Length; i++)
            {
                AnimationClip clip = clips[i].clip;
                if (!clip)
                    continue;
                if (text.Length > 0)
                    text += ",";
                text += clip.name + "(" + clips[i].weight.ToString("0.00") + ")";
            }
            return text.Length > 0 ? text : "none";
        }

        string GetStateName(int hash)
        {
            string name;
            return stateNames.TryGetValue(hash, out name) ? name : hash.ToString();
        }
    }
}
