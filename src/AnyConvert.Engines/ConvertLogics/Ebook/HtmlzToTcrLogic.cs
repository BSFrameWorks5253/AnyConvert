using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for HTMLZ → TCR.</summary>
public sealed class HtmlzToTcrLogic : ConversionPairLogicBase
{
    public override string From => "htmlz";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "HTMLZ to TCR";
}
