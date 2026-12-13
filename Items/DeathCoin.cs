using BO157Fools.Conditions.Effector;

namespace BO157Fools.Items
{
    public static class DeathCoin
    {
        public static readonly string ID = "DeathCoin_SW".Prefix();
        public static readonly string DamageType = "Dmg_DeathCoin".Prefix();

        public static void Init()
        {
            var name = "Death Coin";
            var flav = "\"From Five Nights at Frickbear's 3.\"";
            var desc = "At the start of combat, deal an incredible amount of damage to all Nowaks.\nAt the end of combat, gain 1 coin.";

            var item = NewItem<MultiCustomTriggerEffectWearable>(ID)
                .SetBasicInformation(name, flav, desc, "DeathCoin")
                .SetPrice(5)
                .AddToShop();

            LoadedDBsHandler.CombatDB.AddNewTextColor(DamageType, new()
            {
                topLeft = new Color32(166, 157, 66, byte.MaxValue),
                bottomRight = new Color32(166, 157, 66, byte.MaxValue),
                topRight = Color.red,
                bottomLeft = Color.red,
            });
            LoadedDBsHandler.CombatDB.AddNewSound(DamageType, "event:/157Fools/DeathCoin");

            var targeting = Targeting.AllUnits.FilterUnitByEntityID(Entity_GameIDs.Nowak.ToString()).Join(Targeting.AllUnits.FilterUnitByMainCharacter(true));
            item.SetTriggerEffects(new()
            {
                new()
                {
                    trigger = TriggerCalls.OnFirstTurnStart.ToString(),
                    immediate = false,
                    doesPopup = true,
                    
                    effect = new PerformEffectTriggerEffect(new()
                    {
                        Effects.GenerateEffect(DamageWithCustomDamageTypeEffect.Create(DamageType), 1987, targeting)
                    }),
                    conditions = new()
                    {
                        AnyTargetsOnFieldEffectorCondition.Create(targeting, true, true)
                    }
                },
                new()
                {
                    trigger = TriggerCalls.OnCombatEnd.ToString(),
                    immediate = false,
                    doesPopup = true,
                    
                    effect = new PerformEffectTriggerEffect(new()
                    {
                        Effects.GenerateEffect(CreateScriptable<ExtraCurrencyEffect>(), 1)
                    })
                }
            });
        }
    }
}