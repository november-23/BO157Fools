namespace BO157Fools.Effect
{
    public class DamageWithCustomDamageTypeEffect : CustomDamageEffectBase
    {
        public static EffectSO Create(string specialDamage, bool indirect = false, bool usePreviousExit = false, bool successOnKill = false, bool ignoreShield = false, string deathType = nameof(DeathType_GameIDs.Basic)) => Create<DamageWithCustomDamageTypeEffect>(indirect, usePreviousExit, successOnKill, ignoreShield, deathType, specialDamage);
    }
}