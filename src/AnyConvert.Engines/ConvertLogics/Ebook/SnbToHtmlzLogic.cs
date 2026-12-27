using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for SNB → HTMLZ.</summary>
public sealed class SnbToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "snb";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "SNB to HTMLZ";
}
