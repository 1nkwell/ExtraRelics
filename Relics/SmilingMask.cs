using BaseLib.Utils;
using ExtraRelics.Models;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace ExtraRelics.Relics;

[Pool(typeof(SharedRelicPool))]
public class SmilingMask : ExtraRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Common;

    private const int CardRemovalPrice = 50;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar(nameof(CardRemovalPrice), CardRemovalPrice)];

    public override decimal ModifyMerchantPrice(Player player, MerchantEntry entry, decimal originalPrice)
    {
        if (player != Owner) return originalPrice;

        return entry is MerchantCardRemovalEntry ? DynamicVars[nameof(CardRemovalPrice)].BaseValue : originalPrice;
    }
}