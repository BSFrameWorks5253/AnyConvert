using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for HTMLZ → CBR.</summary>
public sealed class HtmlzToCbrLogic : ConversionPairLogicBase
{
    public override string From => "htmlz";
    public override string To => "cbr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "HTMLZ to CBR";
}
