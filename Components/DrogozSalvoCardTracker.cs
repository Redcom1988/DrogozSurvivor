using RoR2;
using System.Collections.Generic;
using UnityEngine;

namespace DrogozSurvivor.Components
{
    public class DrogozSalvoCardTracker : MonoBehaviour
    {
        readonly HashSet<HealthComponent> reportedEnemies = new HashSet<HealthComponent>();


        public bool TryReport(HealthComponent health)
        {
            return health && reportedEnemies.Add(health);
        }
    }
}
