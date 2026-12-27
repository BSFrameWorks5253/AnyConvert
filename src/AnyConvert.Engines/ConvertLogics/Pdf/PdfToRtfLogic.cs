using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → RTF.</summary>
public sealed class PdfToRtfLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to RTF";
}
