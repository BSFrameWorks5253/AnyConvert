using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → GIMP (XCF).</summary>
public sealed class PdfToXcfLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to GIMP (XCF)";
}
