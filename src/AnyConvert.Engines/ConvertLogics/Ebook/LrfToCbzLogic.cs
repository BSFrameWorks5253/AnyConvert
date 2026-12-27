using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LRF → CBZ.</summary>
public sealed class LrfToCbzLogic : ConversionPairLogicBase
{
    public override string From => "lrf";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LRF to CBZ";
}
