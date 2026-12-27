using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for HTMLZ → LRF.</summary>
public sealed class HtmlzToLrfLogic : ConversionPairLogicBase
{
    public override string From => "htmlz";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "HTMLZ to LRF";
}
