using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → Sun Raster.</summary>
public sealed class PdfToRasLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to Sun Raster";
}
