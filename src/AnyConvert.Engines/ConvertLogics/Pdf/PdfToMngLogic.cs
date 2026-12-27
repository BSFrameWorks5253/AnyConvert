using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → MNG.</summary>
public sealed class PdfToMngLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to MNG";
}
