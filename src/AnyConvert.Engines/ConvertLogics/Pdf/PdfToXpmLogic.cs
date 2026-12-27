using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → XPM.</summary>
public sealed class PdfToXpmLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to XPM";
}
