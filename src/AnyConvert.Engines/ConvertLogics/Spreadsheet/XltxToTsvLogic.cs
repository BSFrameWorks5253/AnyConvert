using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLTX → TSV.</summary>
public sealed class XltxToTsvLogic : ConversionPairLogicBase
{
    public override string From => "xltx";
    public override string To => "tsv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLTX to TSV";
}
