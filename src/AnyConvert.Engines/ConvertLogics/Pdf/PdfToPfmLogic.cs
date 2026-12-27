using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → PFM.</summary>
public sealed class PdfToPfmLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to PFM";
}
