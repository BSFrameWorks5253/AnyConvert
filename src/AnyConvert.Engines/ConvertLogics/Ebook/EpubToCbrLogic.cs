using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for EPUB → CBR.</summary>
public sealed class EpubToCbrLogic : ConversionPairLogicBase
{
    public override string From => "epub";
    public override string To => "cbr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "EPUB to CBR";
}
