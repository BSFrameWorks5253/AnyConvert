using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for KEPUB → HTMLZ.</summary>
public sealed class KepubToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "kepub";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "KEPUB to HTMLZ";
}
