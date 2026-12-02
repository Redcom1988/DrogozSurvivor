using RoR2;

namespace DrogozSurvivor.Modules.Achievements
{
    [RegisterAchievement(DrogozUnlockables.TerrormorphAchievementIdentifier,
        DrogozUnlockables.TerrormorphUnlockableIdentifier,
        DrogozUnlockables.SurvivorAchievementIdentifier, 10u, null)]
    public class DrogozTerrormorphAchievement : BaseMasteryAchievement
    {
        public override string RequiredCharacterBody => Survivors.Drogoz.DrogozSurvivor.BodyName;
        public override float RequiredDifficultyCoefficient => 3f;
    }
}
