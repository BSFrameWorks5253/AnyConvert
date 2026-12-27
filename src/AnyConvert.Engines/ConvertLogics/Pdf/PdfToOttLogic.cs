using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → OTT.</summary>
public sealed class PdfToOttLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to OTT";
}
