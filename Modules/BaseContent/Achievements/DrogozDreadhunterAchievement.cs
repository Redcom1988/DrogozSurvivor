using RoR2;

namespace DrogozSurvivor.Modules.Achievements
{
    [RegisterAchievement(DrogozUnlockables.DreadhunterAchievementIdentifier,
        DrogozUnlockables.DreadhunterUnlockableIdentifier,
        DrogozUnlockables.SurvivorAchievementIdentifier, 10u, null)]
    public class DrogozDreadhunterAchievement : BaseMasteryAchievement
    {
        public override string RequiredCharacterBody => Survivors.Drogoz.DrogozSurvivor.BodyName;
        public override float RequiredDifficultyCoefficient => 3f;
    }
}
