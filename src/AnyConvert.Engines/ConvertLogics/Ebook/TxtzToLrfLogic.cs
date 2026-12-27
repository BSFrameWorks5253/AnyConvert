using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TXTZ → LRF.</summary>
public sealed class TxtzToLrfLogic : ConversionPairLogicBase
{
    public override string From => "txtz";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TXTZ to LRF";
}
