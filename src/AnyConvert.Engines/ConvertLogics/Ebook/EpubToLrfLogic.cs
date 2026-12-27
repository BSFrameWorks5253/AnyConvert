using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for EPUB → LRF.</summary>
public sealed class EpubToLrfLogic : ConversionPairLogicBase
{
    public override string From => "epub";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "EPUB to LRF";
}
