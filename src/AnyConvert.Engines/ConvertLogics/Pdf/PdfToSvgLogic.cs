using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → SVG.</summary>
public sealed class PdfToSvgLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "svg";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to SVG";
}
