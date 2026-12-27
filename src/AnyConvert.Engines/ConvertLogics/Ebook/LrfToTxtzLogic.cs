using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LRF → TXTZ.</summary>
public sealed class LrfToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "lrf";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LRF to TXTZ";
}
