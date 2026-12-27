using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → PSB.</summary>
public sealed class PdfToPsbLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to PSB";
}
