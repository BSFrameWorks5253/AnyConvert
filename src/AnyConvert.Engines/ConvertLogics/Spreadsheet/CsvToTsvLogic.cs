using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for CSV → TSV.</summary>
public sealed class CsvToTsvLogic : ConversionPairLogicBase
{
    public override string From => "csv";
    public override string To => "tsv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "CSV to TSV";
}
