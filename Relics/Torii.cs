using BaseLib.Utils;
using ExtraRelics.Models;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace ExtraRelics.Relics;

[Pool(typeof(SharedRelicPool))]
public class Torii : ExtraRelicModel
{
    public override RelicRarity Rarity =>
        RelicRarity.Rare;

    private const decimal DamageThreshold = 5m;
    private const decimal HpLoss = 1m;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar(nameof(DamageThreshold), DamageThreshold),
        new DynamicVar(nameof(HpLoss), HpLoss)
    ];

    public override decimal ModifyHpLostBeforeOsty(Creature target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner.Creature || amount < 1m || amount > DynamicVars[nameof(DamageThreshold)].BaseValue)
        {
            return amount;
        }

        return DynamicVars[nameof(HpLoss)].BaseValue;
    }

    public override Task AfterModifyingHpLostBeforeOsty()
    {
        Flash();
        return Task.CompletedTask;
    }
}