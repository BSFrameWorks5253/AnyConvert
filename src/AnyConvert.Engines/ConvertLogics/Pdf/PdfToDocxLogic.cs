using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → DOCX.</summary>
public sealed class PdfToDocxLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to DOCX";
}
