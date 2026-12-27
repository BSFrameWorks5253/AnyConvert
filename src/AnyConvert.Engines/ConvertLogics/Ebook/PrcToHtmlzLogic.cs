using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PRC → HTMLZ.</summary>
public sealed class PrcToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "prc";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PRC to HTMLZ";
}
