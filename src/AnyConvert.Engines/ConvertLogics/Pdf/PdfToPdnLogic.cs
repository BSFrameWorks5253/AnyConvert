using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PDF → Paint.NET (PDN).</summary>
public sealed class PdfToPdnLogic : ConversionPairLogicBase
{
    public override string From => "pdf";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PDF to Paint.NET (PDN)";
}
