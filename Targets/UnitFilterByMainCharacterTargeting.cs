namespace BO157Fools.Targets
{
    public class UnitFilterByMainCharacterTargeting : UnitFilterTargetingBase
    {
        public bool mustBeMainCharcter;
        
        protected override bool FilterUnit(IUnit unit, TargetSlotInfo target, SlotsCombat slots, int casterSlotID, bool isCasterCharacter)
        {
            return unit.IsMainCharacter() == mustBeMainCharcter;
        }
    }
}