using System;
using System.Collections.Generic;
using System.Text;

namespace BO157Fools.Effect
{
    public class CheckTargetsHealthCompareToEntryEffect : CheckTargetsEffectBase
    {
        public IntComparison comparison;

        public override bool CheckUnit(IUnit target, CombatStats stats, IUnit caster, bool areTagetSlots, int entryVariable)
        {
            return CompareInts(target.CurrentHealth, entryVariable, comparison);
        }

        public static EffectSO Create(IntComparison comparison, bool allTargetsSuccessful = false)
        {
            var e = Create<CheckTargetsHealthCompareToEntryEffect>(allTargetsSuccessful);
            e.comparison = comparison;

            return e;
        }
    }
}
