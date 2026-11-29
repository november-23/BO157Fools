namespace BO157Fools.Conditions.Effector
{
    public class IsEntityOnFieldEffectorCondition : EffectorConditionSO
    {
        public string entityID;
        public bool needsToBeOnField;
        
        public override bool MeetCondition(IEffectorChecks effector, object args)
        {
            var isOnField = false;
            
            foreach (var u in CombatManager.Instance._stats.UnitsOnField())
            {
                if (u != null && u.EntityID == entityID)
                {
                    isOnField = true;
                    break;
                }
            }

            return isOnField == needsToBeOnField;
        }

        public static EffectorConditionSO Create(string entityID, bool needsToBeOnField)
        {
            var ec = CreateScriptable<IsEntityOnFieldEffectorCondition>();
            ec.entityID = entityID;
            ec.needsToBeOnField = needsToBeOnField;
            
            return ec;
        }
    }
}