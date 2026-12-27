using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBC → HTMLZ.</summary>
public sealed class CbcToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "cbc";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBC to HTMLZ";
}
