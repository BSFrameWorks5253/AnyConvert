using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → GIF.</summary>
public sealed class PdfToGifLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to GIF";
}
