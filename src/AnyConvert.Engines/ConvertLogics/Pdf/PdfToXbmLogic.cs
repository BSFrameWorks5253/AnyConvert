using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → XBM.</summary>
public sealed class PdfToXbmLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to XBM";
}
