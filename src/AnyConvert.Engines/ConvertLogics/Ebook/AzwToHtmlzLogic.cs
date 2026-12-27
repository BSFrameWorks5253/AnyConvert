using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW → HTMLZ.</summary>
public sealed class AzwToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "azw";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW to HTMLZ";
}
