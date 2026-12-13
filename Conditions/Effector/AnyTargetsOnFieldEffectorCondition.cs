namespace BO157Fools.Conditions.Effector
{
    public class AnyTargetsOnFieldEffectorCondition : EffectorConditionSO
    {
        public BaseCombatTargettingSO targeting;
        public bool unitsOnly;
        public bool mustBeOnField;
        
        public override bool MeetCondition(IEffectorChecks effector, object args)
        {
            var anyOnField = false;
            var targets = targeting.GetTargets(CombatManager.Instance._stats.combatSlots, effector.SlotID, effector.IsUnitCharacter);

            foreach (var t in targets)
            {
                if (unitsOnly && !t.HasUnit)
                    continue;

                anyOnField = true;
                break;
            }

            return anyOnField == mustBeOnField;
        }

        public static EffectorConditionSO Create(BaseCombatTargettingSO targeting, bool unitsOnly, bool mustBeOnField)
        {
            var ec = CreateScriptable<AnyTargetsOnFieldEffectorCondition>();
            ec.targeting = targeting;
            ec.unitsOnly = unitsOnly;
            ec.mustBeOnField = mustBeOnField;
            
            return ec;
        }
    }
}