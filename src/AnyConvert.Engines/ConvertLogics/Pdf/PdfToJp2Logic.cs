using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → JPEG 2000.</summary>
public sealed class PdfToJp2Logic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to JPEG 2000";
}
