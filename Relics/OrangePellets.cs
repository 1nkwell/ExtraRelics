using BaseLib.Utils;
using ExtraRelics.Models;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace ExtraRelics.Relics;

[Pool(typeof(SharedRelicPool))]
public class OrangePellets : ExtraRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Shop;

    private readonly HashSet<CardType> _playedCardTypes = [];

    private static readonly HashSet<CardType> ValidCardTypes = [CardType.Attack, CardType.Skill, CardType.Power];

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        CombatState combatState)
    {
        if (side != Owner.Creature.Side)
            return Task.CompletedTask;

        _playedCardTypes.Clear();
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner || !ValidCardTypes.Contains(cardPlay.Card.Type))
            return;

        if (!_playedCardTypes.Add(cardPlay.Card.Type))
            return;

        if (_playedCardTypes.Count < 3)
            return;

        _playedCardTypes.Clear();
        Flash();
        var debuffs = Owner.Creature.Powers
            .Where(p => p.Type == PowerType.Debuff)
            .ToArray();

        foreach (var power in debuffs)
        {
            await PowerCmd.Remove(power);
        }
    }

    public override Task AfterCombatEnd(CombatRoom _)
    {
        _playedCardTypes.Clear();
        return Task.CompletedTask;
    }
}