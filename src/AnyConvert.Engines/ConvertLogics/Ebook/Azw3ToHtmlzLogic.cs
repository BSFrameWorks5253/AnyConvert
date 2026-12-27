using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW3 → HTMLZ.</summary>
public sealed class Azw3ToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "azw3";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW3 to HTMLZ";
}
