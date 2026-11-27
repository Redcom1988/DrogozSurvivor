using System.Collections.Generic;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozMarkComponent : MonoBehaviour
    {
        readonly Dictionary<GameObject, float> sources = new Dictionary<GameObject, float>();

        public void AddSource(GameObject source, float expiryTime)
        {
            if (source)
                sources[source] = expiryTime;
        }

        public bool HasActiveSource(GameObject source)
        {
            if (!source)
                return false;
            float expiryTime;
            if (!sources.TryGetValue(source, out expiryTime))
                return false;
            if (Time.time < expiryTime)
                return true;
            sources.Remove(source);
            return false;
        }
    }
}
