using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSX → TSV.</summary>
public sealed class XlsxToTsvLogic : ConversionPairLogicBase
{
    public override string From => "xlsx";
    public override string To => "tsv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSX to TSV";
}
