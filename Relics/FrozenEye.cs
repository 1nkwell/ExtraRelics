using BaseLib.Utils;
using ExtraRelics.Models;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace ExtraRelics.Relics;

[Pool(typeof(SharedRelicPool))]
public class FrozenEye : ExtraRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Shop;
}