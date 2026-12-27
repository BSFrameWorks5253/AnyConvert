using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBT → LRF.</summary>
public sealed class CbtToLrfLogic : ConversionPairLogicBase
{
    public override string From => "cbt";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBT to LRF";
}
