using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → JPG.</summary>
public sealed class PdfToJpgLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to JPG";
}
