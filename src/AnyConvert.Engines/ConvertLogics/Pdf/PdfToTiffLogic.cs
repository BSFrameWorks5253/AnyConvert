using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → TIFF.</summary>
public sealed class PdfToTiffLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to TIFF";
}
