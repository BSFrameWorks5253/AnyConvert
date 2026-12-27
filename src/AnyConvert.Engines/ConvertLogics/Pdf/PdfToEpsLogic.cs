using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → EPS.</summary>
public sealed class PdfToEpsLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "eps";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to EPS";
}
