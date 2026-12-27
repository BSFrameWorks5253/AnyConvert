using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → EPUB.</summary>
public sealed class PdfToEpubLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "epub";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to EPUB";
}
