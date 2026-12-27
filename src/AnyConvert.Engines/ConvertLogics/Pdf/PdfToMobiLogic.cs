using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → MOBI.</summary>
public sealed class PdfToMobiLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to MOBI";
}
