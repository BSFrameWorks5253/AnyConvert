using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBZ → HTMLZ.</summary>
public sealed class CbzToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "cbz";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBZ to HTMLZ";
}
