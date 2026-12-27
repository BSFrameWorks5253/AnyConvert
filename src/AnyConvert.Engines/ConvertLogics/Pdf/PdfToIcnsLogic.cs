using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → ICNS.</summary>
public sealed class PdfToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to ICNS";
}
