using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → BMP.</summary>
public sealed class PdfToBmpLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to BMP";
}
