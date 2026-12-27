using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LRF → HTMLZ.</summary>
public sealed class LrfToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "lrf";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LRF to HTMLZ";
}
