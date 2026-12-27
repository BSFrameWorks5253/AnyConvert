using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → PCX.</summary>
public sealed class PdfToPcxLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to PCX";
}
