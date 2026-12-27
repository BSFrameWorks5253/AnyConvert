using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → JPEG XL.</summary>
public sealed class PdfToJxlLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to JPEG XL";
}
