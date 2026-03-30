using BaseLib.Utils;
using ExtraRelics.Models;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace ExtraRelics.Relics;

[Pool(typeof(SharedRelicPool))]
public class InkBottle : ExtraRelicModel
{
    private const int CardThreshold = 10;

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override string FlashSfx => "event:/sfx/ui/relic_activate_draw";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar(nameof(CardThreshold), CardThreshold),
        new CardsVar(1)
    ];

    public override bool ShowCounter => true;

    public override int DisplayAmount
    {
        get
        {
            if (!IsActivating)
            {
                return ExtraRelics_CardsPlayed % DynamicVars[nameof(CardThreshold)].IntValue;
            }

            return DynamicVars[nameof(CardThreshold)].IntValue;
        }
    }

    private bool _isActivating;

    private bool IsActivating
    {
        get => _isActivating;
        set
        {
            AssertMutable();
            _isActivating = value;
            UpdateDisplay();
        }
    }

    private int _cardsPlayed;

    [SavedProperty]
    private int ExtraRelics_CardsPlayed
    {
        get => _cardsPlayed;
        set
        {
            AssertMutable();
            _cardsPlayed = value;
            UpdateDisplay();
        }
    }

    private void UpdateDisplay()
    {
        if (IsActivating)
        {
            Status = RelicStatus.Normal;
        }
        else
        {
            int intValue = DynamicVars[nameof(CardThreshold)].IntValue;
            Status = ((ExtraRelics_CardsPlayed % intValue == intValue - 1) ? RelicStatus.Active : RelicStatus.Normal);
        }

        InvokeDisplayAmountChanged();
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner == Owner)
        {
            ExtraRelics_CardsPlayed++;
            int intValue = DynamicVars[nameof(CardThreshold)].IntValue;
            int drawCount = DynamicVars.Cards.IntValue;
            if (CombatManager.Instance.IsInProgress && ExtraRelics_CardsPlayed % intValue == 0)
            {
                TaskHelper.RunSafely(DoActivateVisuals());
                await CardPileCmd.Draw(context, drawCount, Owner);
            }
        }
    }


    private async Task DoActivateVisuals()
    {
        IsActivating = true;
        Flash();
        await Task.Delay(1000);
        IsActivating = false;
    }
}