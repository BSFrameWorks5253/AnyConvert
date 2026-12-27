using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → CBZ.</summary>
public sealed class PdfToCbzLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to CBZ";
}
