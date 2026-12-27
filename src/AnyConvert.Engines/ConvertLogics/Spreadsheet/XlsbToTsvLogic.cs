using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSB → TSV.</summary>
public sealed class XlsbToTsvLogic : ConversionPairLogicBase
{
    public override string From => "xlsb";
    public override string To => "tsv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSB to TSV";
}
