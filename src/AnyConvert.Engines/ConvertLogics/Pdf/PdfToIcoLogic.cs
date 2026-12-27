using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → ICO.</summary>
public sealed class PdfToIcoLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to ICO";
}
