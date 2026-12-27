using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → HWP.</summary>
public sealed class PdfToHwpLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "hwp";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to HWP";
}
