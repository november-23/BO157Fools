using System;
using System.Collections.Generic;
using System.Text;

namespace BO157Fools.Effect
{
    public class ExtraLootWithBlacklistEffect : EffectSO
    {
        public List<string> blacklist = [];
        public bool treasure;
        public bool getLocked = false;

        public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
        {
            exitAmount = entryVariable;

            stats.ModdedPostCombatResults.Add(new ExtraLootWithBlacklistPostCombatResult(treasure, blacklist, entryVariable, getLocked));

            return exitAmount > 0;
        }

        public static EffectSO Create(bool treasure, List<string> blacklist, bool getLocked = false)
        {
            var e = CreateScriptable<ExtraLootWithBlacklistEffect>();
            e.treasure = treasure;
            e.blacklist = blacklist;
            e.getLocked = getLocked;

            return e;
        }
    }
}
