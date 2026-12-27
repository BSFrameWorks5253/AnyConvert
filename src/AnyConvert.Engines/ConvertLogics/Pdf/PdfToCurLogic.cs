using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → CUR.</summary>
public sealed class PdfToCurLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to CUR";
}
