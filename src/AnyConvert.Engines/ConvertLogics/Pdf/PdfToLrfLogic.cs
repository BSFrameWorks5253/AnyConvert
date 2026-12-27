using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → LRF.</summary>
public sealed class PdfToLrfLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to LRF";
}
