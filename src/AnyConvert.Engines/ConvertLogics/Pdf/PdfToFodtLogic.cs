using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → FODT.</summary>
public sealed class PdfToFodtLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to FODT";
}
