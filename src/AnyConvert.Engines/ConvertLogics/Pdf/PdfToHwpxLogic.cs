using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → HWPX.</summary>
public sealed class PdfToHwpxLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "hwpx";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to HWPX";
}
