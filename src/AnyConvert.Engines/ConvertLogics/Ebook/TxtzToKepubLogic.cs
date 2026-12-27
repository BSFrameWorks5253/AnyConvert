using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TXTZ → KEPUB.</summary>
public sealed class TxtzToKepubLogic : ConversionPairLogicBase
{
    public override string From => "txtz";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TXTZ to KEPUB";
}
