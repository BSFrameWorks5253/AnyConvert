using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → LIT.</summary>
public sealed class PdfToLitLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "lit";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to LIT";
}
