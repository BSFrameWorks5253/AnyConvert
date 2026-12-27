using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSM → TSV.</summary>
public sealed class XlsmToTsvLogic : ConversionPairLogicBase
{
    public override string From => "xlsm";
    public override string To => "tsv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSM to TSV";
}
