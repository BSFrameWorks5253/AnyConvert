using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TCR → LRF.</summary>
public sealed class TcrToLrfLogic : ConversionPairLogicBase
{
    public override string From => "tcr";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TCR to LRF";
}
