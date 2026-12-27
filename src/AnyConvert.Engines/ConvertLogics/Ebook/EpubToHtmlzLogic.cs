using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for EPUB → HTMLZ.</summary>
public sealed class EpubToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "epub";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "EPUB to HTMLZ";
}
