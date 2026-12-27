using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for CSV → XLTX.</summary>
public sealed class CsvToXltxLogic : ConversionPairLogicBase
{
    public override string From => "csv";
    public override string To => "xltx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "CSV to XLTX";
}
