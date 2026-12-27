using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for CSV → OTS.</summary>
public sealed class CsvToOtsLogic : ConversionPairLogicBase
{
    public override string From => "csv";
    public override string To => "ots";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "CSV to OTS";
}
