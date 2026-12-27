using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for OTS → TSV.</summary>
public sealed class OtsToTsvLogic : ConversionPairLogicBase
{
    public override string From => "ots";
    public override string To => "tsv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "OTS to TSV";
}
