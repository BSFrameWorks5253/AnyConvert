using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PML → HTMLZ.</summary>
public sealed class PmlToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "pml";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PML to HTMLZ";
}
