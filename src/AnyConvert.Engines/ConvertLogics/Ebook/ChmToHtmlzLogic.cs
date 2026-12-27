using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CHM → HTMLZ.</summary>
public sealed class ChmToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "chm";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CHM to HTMLZ";
}
