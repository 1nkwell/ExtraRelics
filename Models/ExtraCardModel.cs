using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace ExtraRelics.Models;

public abstract class ExtraCardModel(
    int baseCost,
    CardType type,
    CardRarity rarity,
    TargetType target,
    bool showInCardLibrary = true,
    bool autoAdd = true
) : CustomCardModel(baseCost, type, rarity, target, showInCardLibrary, autoAdd)
{
    private string GetCardName() =>
        Id.Entry.StartsWith("EXTRARELICS-")
            ? Id.Entry.Replace("EXTRARELICS-", "").ToLowerInvariant()
            : Id.Entry;

    public override string PortraitPath =>
        $"res://images/cards/{GetCardName()}.png";
}