using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for CSV → XLT.</summary>
public sealed class CsvToXltLogic : ConversionPairLogicBase
{
    public override string From => "csv";
    public override string To => "xlt";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "CSV to XLT";
}
