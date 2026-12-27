using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBT → HTMLZ.</summary>
public sealed class CbtToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "cbt";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBT to HTMLZ";
}
