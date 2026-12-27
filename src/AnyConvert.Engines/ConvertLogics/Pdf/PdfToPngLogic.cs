using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → PNG.</summary>
public sealed class PdfToPngLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to PNG";
}
