using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for MOBI → HTMLZ.</summary>
public sealed class MobiToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "mobi";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "MOBI to HTMLZ";
}
