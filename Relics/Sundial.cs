using BaseLib.Utils;
using ExtraRelics.Models;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace ExtraRelics.Relics;

[Pool(typeof(SharedRelicPool))]
public class Sundial : ExtraRelicModel
{
    private const int ShuffleThreshold = 3;

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar(nameof(ShuffleThreshold), ShuffleThreshold),
        new EnergyVar(2)
    ];

    public override bool ShowCounter => true;

    public override int DisplayAmount
    {
        get
        {
            if (!IsActivating)
            {
                return ExtraRelics_Shuffles % DynamicVars[nameof(ShuffleThreshold)].IntValue;
            }

            return DynamicVars[nameof(ShuffleThreshold)].IntValue;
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

    private int _shuffles;

    [SavedProperty]
    private int ExtraRelics_Shuffles
    {
        get => _shuffles;
        set
        {
            AssertMutable();
            _shuffles = value;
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
            int intValue = DynamicVars[nameof(ShuffleThreshold)].IntValue;
            Status = (ExtraRelics_Shuffles % intValue == intValue - 1) ? RelicStatus.Active : RelicStatus.Normal;
        }

        InvokeDisplayAmountChanged();
    }

    public override async Task AfterShuffle(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner)
        {
            return;
        }

        ExtraRelics_Shuffles++;
        int intValue = DynamicVars[nameof(ShuffleThreshold)].IntValue;
        if (CombatManager.Instance.IsInProgress && ExtraRelics_Shuffles % intValue == 0)
        {
            TaskHelper.RunSafely(DoActivateVisuals());
            await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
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