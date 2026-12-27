using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for SDC → TSV.</summary>
public sealed class SdcToTsvLogic : ConversionPairLogicBase
{
    public override string From => "sdc";
    public override string To => "tsv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "SDC to TSV";
}
