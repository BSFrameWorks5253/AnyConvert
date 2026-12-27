using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → TCR.</summary>
public sealed class PdfToTcrLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "tcr";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to TCR";
}
