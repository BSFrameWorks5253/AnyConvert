using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLT → TSV.</summary>
public sealed class XltToTsvLogic : ConversionPairLogicBase
{
    public override string From => "xlt";
    public override string To => "tsv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLT to TSV";
}
