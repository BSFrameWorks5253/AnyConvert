using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for CSV → XLSX.</summary>
public sealed class CsvToXlsxLogic : ConversionPairLogicBase
{
    public override string From => "csv";
    public override string To => "xlsx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "CSV to XLSX";
}
