using BaseLib.Utils;
using ExtraRelics.Models;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace ExtraRelics.Relics;

[Pool(typeof(SharedRelicPool))]
public class IncenseBurner : ExtraRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    private const int TurnThreshold = 6;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<IntangiblePower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar(nameof(TurnThreshold), TurnThreshold),
        new PowerVar<IntangiblePower>(1)
    ];

    public override bool ShowCounter => true;

    public override int DisplayAmount
    {
        get
        {
            if (!IsActivating)
                return ExtraRelics_TurnCounter % DynamicVars[nameof(TurnThreshold)].IntValue;

            return DynamicVars[nameof(TurnThreshold)].IntValue;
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

    private int _turnCounter;

    [SavedProperty]
    private int ExtraRelics_TurnCounter
    {
        get => _turnCounter;
        set
        {
            AssertMutable();
            _turnCounter = value;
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
            int intValue = DynamicVars[nameof(TurnThreshold)].IntValue;
            Status = ((ExtraRelics_TurnCounter % intValue == intValue - 1) ? RelicStatus.Active : RelicStatus.Normal);
        }

        InvokeDisplayAmountChanged();
    }

    public override async Task AfterPlayerTurnStartEarly(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner) return;

        ExtraRelics_TurnCounter++;
        if (ExtraRelics_TurnCounter % TurnThreshold != 0) return;

        TaskHelper.RunSafely(DoActivateVisuals());
        await PowerCmd.Apply<IntangiblePower>(
            player.Creature, DynamicVars["IntangiblePower"].BaseValue, player.Creature, null
        );
    }

    private async Task DoActivateVisuals()
    {
        IsActivating = true;
        Flash();
        await Task.Delay(1000);
        IsActivating = false;
    }
}