using BO157Fools.Conditions.Effector;

namespace BO157Fools.Items
{
    public static class DeathCoin
    {
        public static readonly string ID = "DeathCoin_TW".Prefix();
        public static readonly string DamageType = "Dmg_DeathCoin".Prefix();

        public static void Init()
        {
            var name = "Death Coin";
            var flav = "\"From Five Nights at Frickbear's 3.\"";
            var desc = "At the start of combat, deal an incredible amount of damage to Nowak.\nAt the end of combat, gain 1 coin.";

            var item = NewItem<MultiCustomTriggerEffectWearable>(ID)
                .SetBasicInformation(name, flav, desc, "DeathCoin")
                .SetPrice(10)
                .AddToTreasure();

            LoadedDBsHandler.CombatDB.AddNewTextColor(DamageType, new()
            {
                topLeft = new Color32(166, 157, 66, byte.MaxValue),
                bottomRight = new Color32(166, 157, 66, byte.MaxValue),
                topRight = Color.red,
                bottomLeft = Color.red,
            });
            LoadedDBsHandler.CombatDB.AddNewSound(DamageType, "event:/157Fools/DeathCoin");
            item.SetTriggerEffects(new()
            {
                new()
                {
                    trigger = TriggerCalls.OnFirstTurnStart.ToString(),
                    immediate = false,
                    doesPopup = true,
                    
                    effect = new PerformEffectTriggerEffect(new()
                    {
                        Effects.GenerateEffect(DamageWithCustomDamageTypeEffect.Create(DamageType), 1987, Targeting.AllUnits.FilterUnitByEntityID(Entity_GameIDs.Nowak.ToString()))
                    }),
                    conditions = new()
                    {
                        IsEntityOnFieldEffectorCondition.Create(Entity_GameIDs.Nowak.ToString(), true)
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