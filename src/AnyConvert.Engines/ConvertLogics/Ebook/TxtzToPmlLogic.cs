using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TXTZ → PML.</summary>
public sealed class TxtzToPmlLogic : ConversionPairLogicBase
{
    public override string From => "txtz";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TXTZ to PML";
}
