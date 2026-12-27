using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → APNG.</summary>
public sealed class PdfToApngLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to APNG";
}
