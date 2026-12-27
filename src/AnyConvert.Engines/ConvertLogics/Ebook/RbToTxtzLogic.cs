using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for RB → TXTZ.</summary>
public sealed class RbToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "rb";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "RB to TXTZ";
}
