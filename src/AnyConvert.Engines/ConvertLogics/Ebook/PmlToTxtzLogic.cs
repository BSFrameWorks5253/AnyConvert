using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PML → TXTZ.</summary>
public sealed class PmlToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "pml";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PML to TXTZ";
}
