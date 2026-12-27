using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → PSD.</summary>
public sealed class PdfToPsdLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to PSD";
}
