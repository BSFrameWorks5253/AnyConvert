using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBT → RB.</summary>
public sealed class CbtToRbLogic : ConversionPairLogicBase
{
    public override string From => "cbt";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBT to RB";
}
