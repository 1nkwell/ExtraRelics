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

    public override int DisplayAmount => ExtraRelics_Charges;

    private int _charges = MaxCharges;

    [SavedProperty]
    private int ExtraRelics_Charges
    {
        get => _charges;
        set
        {
            AssertMutable();
            _charges = value;
            UpdateStatus();
        }
    }

    private void UpdateStatus()
    {
        Status = ExtraRelics_Charges <= 0 ? RelicStatus.Disabled : RelicStatus.Normal;
        InvokeDisplayAmountChanged();
    }

    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? source)
    {
        if (ExtraRelics_Charges <= 0)
            return;

        if (card.Owner != Owner)
            return;

        if (card.Pile?.Type != PileType.Deck)
            return;

        if (card.Type != CardType.Curse)
            return;

        Flash();
        ExtraRelics_Charges--;

        await CardPileCmd.RemoveFromDeck(card);
    }
}
