using BaseLib.Utils;
using ExtraRelics.Models;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace ExtraRelics.Relics;

[Pool(typeof(SilentRelicPool))]
public class TheSpecimen : ExtraRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Rare;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<PoisonPower>()];

    public override async Task AfterDeath(PlayerChoiceContext choiceContext,
        Creature creature, bool wasRemovalPrevented, float deathAnimLength)
    {
        if (creature.Side == Owner.Creature.Side)
            return;
        
        var combatState = Owner.Creature.CombatState;
        if (combatState == null)
            return;

        var poison = creature.GetPower<PoisonPower>();
        if (poison == null || poison.Amount <= 0)
            return;

        var aliveEnemies = combatState.HittableEnemies
            .Where(c => c != creature).ToArray();
        if (aliveEnemies.Length == 0)
            return;

        var target = combatState.RunState.Rng.CombatTargets.NextItem(aliveEnemies);
        if (target == null)
            return;

        Flash();
        await PowerCmd.Apply<PoisonPower>(target, poison.Amount, Owner.Creature, null);
    }
}