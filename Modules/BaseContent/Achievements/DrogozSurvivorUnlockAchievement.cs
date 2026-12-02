using RoR2;
using RoR2.Achievements;
using UnityEngine;

namespace DrogozSurvivor.Modules.Achievements
{
    [RegisterAchievement(DrogozUnlockables.SurvivorAchievementIdentifier,
        DrogozUnlockables.SurvivorUnlockableIdentifier, null, 3u, null)]
    public class DrogozSurvivorUnlockAchievement : BaseAchievement
    {
        public override void OnInstall()
        {
            base.OnInstall();
            TeleporterInteraction.onTeleporterChargedGlobal += OnTeleporterCharged;
        }

        public override void OnUninstall()
        {
            TeleporterInteraction.onTeleporterChargedGlobal -= OnTeleporterCharged;
            base.OnUninstall();
        }

        void OnTeleporterCharged(TeleporterInteraction teleporterInteraction)
        {
            if (!Run.instance || Run.instance.GetType() != typeof(Run))
                return;

            SceneDef sceneDef = SceneCatalog.GetSceneDefForCurrentScene();
            if (sceneDef && sceneDef.stageOrder >= 3)
            {
                Grant();
            }
        }
    }
}
