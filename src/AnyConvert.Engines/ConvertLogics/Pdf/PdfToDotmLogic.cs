using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → DOTM.</summary>
public sealed class PdfToDotmLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to DOTM";
}
