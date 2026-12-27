using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for HTMLZ → EPUB.</summary>
public sealed class HtmlzToEpubLogic : ConversionPairLogicBase
{
    public override string From => "htmlz";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "HTMLZ to EPUB";
}
