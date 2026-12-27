using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TXTZ → HTMLZ.</summary>
public sealed class TxtzToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "txtz";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TXTZ to HTMLZ";
}
