using BaseLib.Utils;
using ExtraRelics.Models;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace ExtraRelics.Relics;

[Pool(typeof(SharedRelicPool))]
public class MedicalKit : ExtraRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Shop;

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay card)
    {
        if (card.Card.Owner != Owner)
            return;

        if (card.Card.Type != CardType.Status)
            return;

        Flash();

        await CardCmd.Exhaust(context, card.Card);
    }
}