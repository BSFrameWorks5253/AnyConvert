using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TXTZ → TCR.</summary>
public sealed class TxtzToTcrLogic : ConversionPairLogicBase
{
    public override string From => "txtz";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TXTZ to TCR";
}
