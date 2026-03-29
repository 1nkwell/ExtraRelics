using BaseLib.Utils;
using ExtraRelics.Models;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace ExtraRelics.Relics;

[Pool(typeof(SharedRelicPool))]
public class BlueCandle : ExtraRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    private const int HpLoss = 1;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar(nameof(HpLoss), HpLoss)];

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay card)
    {
        if (card.Card.Owner != Owner)
            return;

        if (card.Card.Type != CardType.Curse)
            return;

        Flash();

        await CreatureCmd.Damage(
            context, 
            Owner.Creature, 
            DynamicVars[nameof(HpLoss)].BaseValue, 
            ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, 
            card.Card
        );

        await CardCmd.Exhaust(context, card.Card);
    }
}
