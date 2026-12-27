using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → TGA.</summary>
public sealed class PdfToTgaLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to TGA";
}
