using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → JEF.</summary>
public sealed class PdfToJefLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "jef";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to JEF";
}
