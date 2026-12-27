using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → DOCM.</summary>
public sealed class PdfToDocmLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to DOCM";
}
