using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TCR → TXTZ.</summary>
public sealed class TcrToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "tcr";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TCR to TXTZ";
}
