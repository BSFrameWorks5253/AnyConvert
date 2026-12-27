using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → HTMLZ.</summary>
public sealed class PdfToHtmlzLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "htmlz";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to HTMLZ";
}
