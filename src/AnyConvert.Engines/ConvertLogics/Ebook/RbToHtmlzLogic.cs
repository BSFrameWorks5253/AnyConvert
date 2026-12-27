using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for RB → HTMLZ.</summary>
public sealed class RbToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "rb";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "RB to HTMLZ";
}
