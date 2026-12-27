using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → DOTX.</summary>
public sealed class PdfToDotxLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to DOTX";
}
