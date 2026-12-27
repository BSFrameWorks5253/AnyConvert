using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for HTMLZ → AZW3.</summary>
public sealed class HtmlzToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "htmlz";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "HTMLZ to AZW3";
}
