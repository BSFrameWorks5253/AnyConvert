using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for CSV → ODS.</summary>
public sealed class CsvToOdsLogic : ConversionPairLogicBase
{
    public override string From => "csv";
    public override string To => "ods";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "CSV to ODS";
}
