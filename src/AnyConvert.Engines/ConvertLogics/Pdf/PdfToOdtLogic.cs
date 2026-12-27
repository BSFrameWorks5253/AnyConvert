using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → ODT.</summary>
public sealed class PdfToOdtLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to ODT";
}
