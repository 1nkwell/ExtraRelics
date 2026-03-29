using BaseLib.Utils;
using ExtraRelics.Models;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace ExtraRelics.Relics;

[Pool(typeof(SharedRelicPool))]
public class DeadBranch : ExtraRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override async Task AfterCardExhausted(PlayerChoiceContext context, CardModel card, bool causedByEthereal)
    {
        if (card.Owner != Owner)
            return;

        Flash();

        var cards = CardFactory.GetDistinctForCombat(
            Owner,
            Owner.Character.CardPool.GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint),
            1,
            Owner.RunState.Rng.CombatCardGeneration
        ).ToList();

        if (cards.Count > 0)
        {
            await CardPileCmd.AddGeneratedCardToCombat(cards[0], PileType.Hand, addedByPlayer: true);
        }
    }
}
