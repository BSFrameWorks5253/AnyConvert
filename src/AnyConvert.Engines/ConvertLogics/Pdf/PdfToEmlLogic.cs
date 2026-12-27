using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → EML.</summary>
public sealed class PdfToEmlLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to EML";
}
