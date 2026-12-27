using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for CSV → XLSM.</summary>
public sealed class CsvToXlsmLogic : ConversionPairLogicBase
{
    public override string From => "csv";
    public override string To => "xlsm";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "CSV to XLSM";
}
