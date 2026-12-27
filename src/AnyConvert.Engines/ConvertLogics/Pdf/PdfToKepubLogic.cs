using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → KEPUB.</summary>
public sealed class PdfToKepubLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to KEPUB";
}
