using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → DDS.</summary>
public sealed class PdfToDdsLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to DDS";
}
