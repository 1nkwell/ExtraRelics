using BaseLib.Utils;
using ExtraRelics.Models;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace ExtraRelics.Relics;

[Pool(typeof(SharedRelicPool))]
public class Calipers : ExtraRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(15m, ValueProp.Unpowered)];

    public override bool ShouldClearBlock(Creature creature)
    {
        return creature != Owner.Creature;
    }

    public override async Task AfterPreventingBlockClear(AbstractModel preventer, Creature creature)
    {
        if (this != preventer || creature != Owner.Creature)
            return;

        if (creature.Block > 15)
        {
            Flash();
            await CreatureCmd.LoseBlock(creature, 15m);
        }
        else
        {
            await CreatureCmd.LoseBlock(creature, creature.Block);
        }
    }
}