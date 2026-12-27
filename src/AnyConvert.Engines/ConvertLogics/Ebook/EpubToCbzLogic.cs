using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for EPUB → CBZ.</summary>
public sealed class EpubToCbzLogic : ConversionPairLogicBase
{
    public override string From => "epub";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "EPUB to CBZ";
}
