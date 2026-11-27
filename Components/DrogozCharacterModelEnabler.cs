using RoR2;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozCharacterModelEnabler : MonoBehaviour
    {
        void Awake()
        {
            CharacterModel model = GetComponent<CharacterModel>();
            if (!model)
                model = GetComponentInChildren<CharacterModel>(true);
            if (model)
                model.enabled = true;
        }
    }
}
