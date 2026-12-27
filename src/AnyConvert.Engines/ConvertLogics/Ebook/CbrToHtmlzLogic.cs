using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBR → HTMLZ.</summary>
public sealed class CbrToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "cbr";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBR to HTMLZ";
}
