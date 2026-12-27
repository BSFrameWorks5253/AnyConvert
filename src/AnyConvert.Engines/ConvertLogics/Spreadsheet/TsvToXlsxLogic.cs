using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for TSV → XLSX.</summary>
public sealed class TsvToXlsxLogic : ConversionPairLogicBase
{
    public override string From => "tsv";
    public override string To => "xlsx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "TSV to XLSX";
}
