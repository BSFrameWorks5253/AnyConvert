using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → DPX.</summary>
public sealed class PdfToDpxLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to DPX";
}
