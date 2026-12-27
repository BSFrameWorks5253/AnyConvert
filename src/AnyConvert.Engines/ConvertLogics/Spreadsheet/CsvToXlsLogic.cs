using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for CSV → XLS.</summary>
public sealed class CsvToXlsLogic : ConversionPairLogicBase
{
    public override string From => "csv";
    public override string To => "xls";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "CSV to XLS";
}
