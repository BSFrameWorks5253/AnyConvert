using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for XLSX → PDF.</summary>
public sealed class XlsxToPdfLogic : ConversionPairLogicBase
{
    public override string From => "xlsx";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "XLSX to PDF";
}
