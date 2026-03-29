using BaseLib.Utils;
using ExtraRelics.Models;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace ExtraRelics.Relics;

[Pool(typeof(SharedRelicPool))]
public class Omamori : ExtraRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Common;

    private const int MaxCharges = 2;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar(nameof(MaxCharges), MaxCharges)];

    public override bool ShowCounter => true;

    public override int DisplayAmount => ChargesRemaining;

    private int _chargesRemaining;

    [SavedProperty]
    private int ChargesRemaining
    {
        get => _chargesRemaining;
        set
        {
            AssertMutable();
            _chargesRemaining = value;
            UpdateStatus();
        }
    }

    private void UpdateStatus()
    {
        Status = ChargesRemaining <= 0 ? RelicStatus.Disabled : RelicStatus.Normal;
        InvokeDisplayAmountChanged();
    }

    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? source)
    {
        if (ChargesRemaining <= 0)
            return;

        if (card.Owner != Owner)
            return;

        if (card.Pile?.Type != PileType.Deck)
            return;

        if (card.Type != CardType.Curse)
            return;

        Flash();
        ChargesRemaining--;

        await CardPileCmd.RemoveFromDeck(card);
    }
}
