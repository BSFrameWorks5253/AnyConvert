using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → EMF.</summary>
public sealed class PdfToEmfLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "emf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to EMF";
}
