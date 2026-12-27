using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBR → LRF.</summary>
public sealed class CbrToLrfLogic : ConversionPairLogicBase
{
    public override string From => "cbr";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBR to LRF";
}
