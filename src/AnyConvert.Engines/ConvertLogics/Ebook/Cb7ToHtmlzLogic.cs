using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CB7 → HTMLZ.</summary>
public sealed class Cb7ToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "cb7";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CB7 to HTMLZ";
}
