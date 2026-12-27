using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for HTMLZ → KEPUB.</summary>
public sealed class HtmlzToKepubLogic : ConversionPairLogicBase
{
    public override string From => "htmlz";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "HTMLZ to KEPUB";
}
