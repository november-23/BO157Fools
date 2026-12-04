using System;
using System.Collections.Generic;
using System.Text;

namespace BO157Fools.Effect
{
    public class DamageByEntryOrPrevExitIfFullHealth : CustomDamageEffectBase
    {
        public override int BaseDamageAmount(IUnit unit, TargetSlotInfo target, CombatStats stats, IUnit caster, bool areTargetSlots, int entryVariable, bool indirect)
        {
            if (unit.CurrentHealth >= unit.MaximumHealth)
                return PreviousExitValue;
            else
                return entryVariable;
        }

        public static EffectSO Create(bool indirect = false, bool usePreviousExit = false, bool successOnKill = false, bool ignoreShield = false, string deathType = nameof(DeathType_GameIDs.Basic), string specialDamage = "")
        {
            var e = Create<DamageByEntryOrPrevExitIfFullHealth>(indirect, usePreviousExit, successOnKill, ignoreShield, deathType, specialDamage);

            return e;
        }
    }
}
