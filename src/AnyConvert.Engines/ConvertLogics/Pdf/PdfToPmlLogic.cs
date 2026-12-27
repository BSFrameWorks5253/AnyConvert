using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → PML.</summary>
public sealed class PdfToPmlLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to PML";
}
