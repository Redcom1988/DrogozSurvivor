using DrogozSurvivor.Modules;
using System.Collections.Generic;
using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    [DefaultExecutionOrder(200)]
    public class DrogozAnimationLogger : MonoBehaviour
    {
        static readonly string[] StateNames =
        {
            "Idle", "Run", "TurnLeft", "TurnRight", "JumpPre", "Jump", "Fall", "Land", "BoosterFlight",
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
        CharacterDirection direction;
        Transform rootBone;
        Transform pelvisBone;
        int[] lastStateHashes;
        string lastBaseClips;
        float nextAttackReport;
        float nextFacingReport;

        void Awake()
        {
            foreach (string name in StateNames)
                stateNames[Animator.StringToHash(name)] = name;
            foreach (string name in AttackStateNames)
                attackStates.Add(Animator.StringToHash(name));

            animator = GetComponentInChildren<Animator>(true);
            body = GetComponentInParent<CharacterBody>(true);
            input = body ? body.inputBank : null;
            direction = body ? body.GetComponent<CharacterDirection>() : null;
            rootBone = animator ? FindTransform(animator.transform, "root") : null;
            pelvisBone = animator ? FindTransform(animator.transform, "pelvis") : null;
            if (animator)
                lastStateHashes = new int[animator.layerCount];
        }

        void LateUpdate()
        {
            if (!animator || !animator.enabled || lastStateHashes == null ||
                !DrogozConfig.IsDebugTagEnabled("Animation"))
                return;
            if (!body || !body.isPlayerControlled || !body.hasEffectiveAuthority ||
                !body.healthComponent || !body.healthComponent.alive)
                return;
            if (!input && body)
                input = body.inputBank;

            bool changed = false;
            bool attackActive = false;
            for (int i = 0; i < animator.layerCount; i++)
            {
                AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(i);
                if (lastStateHashes[i] != state.fullPathHash)
                {
                    lastStateHashes[i] = state.fullPathHash;
                    changed = true;
                }
                attackActive |= attackStates.Contains(state.shortNameHash);
            }

            bool facingReportDue = Time.unscaledTime >= nextFacingReport;
            bool attackReportDue = attackActive && Time.unscaledTime >= nextAttackReport;
            if (!changed && !facingReportDue && !attackReportDue)
                return;

            string message = "Drogoz animation:";
            for (int i = 0; i < animator.layerCount; i++)
            {
                AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(i);
                string layerName = animator.GetLayerName(i);
                string stateName = GetStateName(state.shortNameHash);
                message += " [" + layerName + ":" + stateName + "(" + state.fullPathHash +
                    ") t=" + state.normalizedTime.ToString("0.00") + " w=" +
                    animator.GetLayerWeight(i).ToString("0.00") + "]";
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
                Transform modelTransform = body.modelLocator ? body.modelLocator.modelTransform : null;
                Vector3 localMove = facingTransform.InverseTransformDirection(input.moveVector);
                Vector3 localLook = facingTransform.InverseTransformDirection(input.aimDirection);
                Vector3 flatAim = input.aimDirection;
                flatAim.y = 0f;
                float aimYaw = Mathf.Atan2(flatAim.x, flatAim.z) * Mathf.Rad2Deg;
                message += " move=" + input.moveVector + " localMove=" + localMove +
                    " look=" + input.aimDirection + " localLook=" + localLook +
                    " aimYaw=" + aimYaw.ToString("0.0") +
                    " facingYaw=" + facingTransform.eulerAngles.y.ToString("0.0") +
                    " modelYaw=" + (modelTransform ? modelTransform.eulerAngles.y.ToString("0.0") : "none");
                if (direction)
                    message += " directionYaw=" + direction.yaw.ToString("0.0") +
                        " dirMove=" + direction.moveVector +
                        " dirTarget=" + (direction.targetTransform ? direction.targetTransform.name : "none");
                if (rootBone)
                {
                    Quaternion localRoot = modelTransform ?
                        Quaternion.Inverse(modelTransform.rotation) * rootBone.rotation : rootBone.localRotation;
                    message += " rootYaw=" + rootBone.eulerAngles.y.ToString("0.0") +
                        " rootLocal=" + localRoot.eulerAngles.ToString("0.0");
                }
                if (pelvisBone)
                {
                    Vector3 pelvisForward = pelvisBone.forward;
                    pelvisForward.y = 0f;
                    float pelvisYaw = Mathf.Atan2(pelvisForward.x, pelvisForward.z) * Mathf.Rad2Deg;
                    message += " pelvisYaw=" + pelvisYaw.ToString("0.0") +
                        " pelvisLocal=" + pelvisBone.localRotation.eulerAngles.ToString("0.0");
                }
                message += " sprinting=" + body.isSprinting;
            }
            if (body.characterMotor)
                message += " velocity=" + body.characterMotor.velocity +
                    " grounded=" + body.characterMotor.isGrounded;
            message += " MoveX=" + animator.GetFloat("MoveX") +
                " MoveY=" + animator.GetFloat("MoveY") +
                " AimX=" + animator.GetFloat("AimX") +
                " AimY=" + animator.GetFloat("AimY") +
                " Boosting=" + animator.GetBool("Boosting");

            Log.Debug("Animation", message);
            if (facingReportDue)
                nextFacingReport = Time.unscaledTime + 0.25f;
            if (attackReportDue)
                nextAttackReport = Time.unscaledTime + 1f;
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

        static Transform FindTransform(Transform root, string name)
        {
            if (root.name == name)
                return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform found = FindTransform(root.GetChild(i), name);
                if (found)
                    return found;
            }
            return null;
        }
    }
}
