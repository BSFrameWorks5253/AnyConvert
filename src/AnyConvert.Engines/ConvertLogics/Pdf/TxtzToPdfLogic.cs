using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for TXTZ → PDF.</summary>
public sealed class TxtzToPdfLogic : ConversionPairLogicBase
{
    public override string From => "txtz";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "TXTZ to PDF";
}
