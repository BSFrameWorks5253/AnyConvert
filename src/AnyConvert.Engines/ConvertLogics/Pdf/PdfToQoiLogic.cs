using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → QOI.</summary>
public sealed class PdfToQoiLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to QOI";
}
