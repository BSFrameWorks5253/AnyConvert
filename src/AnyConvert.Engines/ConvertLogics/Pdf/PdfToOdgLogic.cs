using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → ODG.</summary>
public sealed class PdfToOdgLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "odg";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to ODG";
}
