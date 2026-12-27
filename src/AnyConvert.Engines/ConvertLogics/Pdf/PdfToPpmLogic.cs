using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → PPM.</summary>
public sealed class PdfToPpmLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to PPM";
}
