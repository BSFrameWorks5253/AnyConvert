using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → SVGZ.</summary>
public sealed class PdfToSvgzLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "svgz";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to SVGZ";
}
