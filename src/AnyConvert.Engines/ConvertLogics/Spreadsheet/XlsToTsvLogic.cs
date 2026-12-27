using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLS → TSV.</summary>
public sealed class XlsToTsvLogic : ConversionPairLogicBase
{
    public override string From => "xls";
    public override string To => "tsv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLS to TSV";
}
