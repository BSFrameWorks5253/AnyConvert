using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → HEIC.</summary>
public sealed class PdfToHeicLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to HEIC";
}
