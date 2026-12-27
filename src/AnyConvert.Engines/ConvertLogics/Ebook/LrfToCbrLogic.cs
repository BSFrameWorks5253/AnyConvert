using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LRF → CBR.</summary>
public sealed class LrfToCbrLogic : ConversionPairLogicBase
{
    public override string From => "lrf";
    public override string To => "cbr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LRF to CBR";
}
