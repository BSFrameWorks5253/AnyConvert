using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → WEBP.</summary>
public sealed class PdfToWebpLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to WEBP";
}
