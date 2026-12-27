using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → SGI.</summary>
public sealed class PdfToSgiLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to SGI";
}
