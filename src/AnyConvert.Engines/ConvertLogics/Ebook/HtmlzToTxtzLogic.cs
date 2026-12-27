using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for HTMLZ → TXTZ.</summary>
public sealed class HtmlzToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "htmlz";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "HTMLZ to TXTZ";
}
