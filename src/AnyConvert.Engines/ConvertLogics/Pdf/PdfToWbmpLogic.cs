using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → WBMP.</summary>
public sealed class PdfToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to WBMP";
}
