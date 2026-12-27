using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → RB.</summary>
public sealed class PdfToRbLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to RB";
}
