using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for TSV → OTS.</summary>
public sealed class TsvToOtsLogic : ConversionPairLogicBase
{
    public override string From => "tsv";
    public override string To => "ots";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "TSV to OTS";
}
