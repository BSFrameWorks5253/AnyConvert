using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBZ → LRF.</summary>
public sealed class CbzToLrfLogic : ConversionPairLogicBase
{
    public override string From => "cbz";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBZ to LRF";
}
