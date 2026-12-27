using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → CBR.</summary>
public sealed class PdfToCbrLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "cbr";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to CBR";
}
