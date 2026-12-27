using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for SNB → TXTZ.</summary>
public sealed class SnbToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "snb";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "SNB to TXTZ";
}
