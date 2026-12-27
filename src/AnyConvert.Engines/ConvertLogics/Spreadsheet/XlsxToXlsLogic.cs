using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSX → XLS.</summary>
public sealed class XlsxToXlsLogic : ConversionPairLogicBase
{
    public override string From => "xlsx";
    public override string To => "xls";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSX to XLS";
}
