using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → AVIF.</summary>
public sealed class PdfToAvifLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to AVIF";
}
