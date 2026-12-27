using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PRC → TXTZ.</summary>
public sealed class PrcToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "prc";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PRC to TXTZ";
}
