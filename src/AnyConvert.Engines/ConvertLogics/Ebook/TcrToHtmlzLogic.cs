using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TCR → HTMLZ.</summary>
public sealed class TcrToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "tcr";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TCR to HTMLZ";
}
