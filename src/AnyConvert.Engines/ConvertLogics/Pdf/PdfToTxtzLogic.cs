using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → TXTZ.</summary>
public sealed class PdfToTxtzLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "txtz";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to TXTZ";
}
