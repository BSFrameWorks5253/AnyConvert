using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → SNB.</summary>
public sealed class PdfToSnbLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to SNB";
}
