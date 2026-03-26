using BaseLib.Abstracts;

namespace ExtraRelics.Models;

public abstract class ExtraRelicModel : CustomRelicModel
{
    private string GetRelicName() => 
        Id.Entry.StartsWith("EXTRARELICS-") 
            ? Id.Entry.Replace("EXTRARELICS-", "").ToLowerInvariant()
            : Id.Entry;
    public override string PackedIconPath =>
        $"res://images/small/{GetRelicName()}.png";

    protected override string PackedIconOutlinePath =>
        $"res://images/outline/{GetRelicName()}_outline.png";

    protected override string BigIconPath =>
        $"res://images/large/{GetRelicName()}.png";
}