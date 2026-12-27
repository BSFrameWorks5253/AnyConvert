using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLS → XLSX.</summary>
public sealed class XlsToXlsxLogic : ConversionPairLogicBase
{
    public override string From => "xls";
    public override string To => "xlsx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLS to XLSX";
}
