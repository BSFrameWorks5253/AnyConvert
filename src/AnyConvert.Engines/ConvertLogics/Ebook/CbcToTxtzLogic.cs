using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBC → TXTZ.</summary>
public sealed class CbcToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "cbc";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBC to TXTZ";
}
