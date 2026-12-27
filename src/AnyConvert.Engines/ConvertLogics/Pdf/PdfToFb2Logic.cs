using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → FB2.</summary>
public sealed class PdfToFb2Logic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to FB2";
}
