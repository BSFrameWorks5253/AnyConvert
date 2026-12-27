using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → PS.</summary>
public sealed class PdfToPsLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "ps";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to PS";
}
