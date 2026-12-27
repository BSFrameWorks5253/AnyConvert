using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → DST.</summary>
public sealed class PdfToDstLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to DST";
}
