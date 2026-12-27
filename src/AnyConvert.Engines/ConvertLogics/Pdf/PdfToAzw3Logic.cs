using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → AZW3.</summary>
public sealed class PdfToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to AZW3";
}
