using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for OMV → TSV.</summary>
public sealed class OmvToTsvLogic : ConversionPairLogicBase
{
    public override string From => "omv";
    public override string To => "tsv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "OMV to TSV";
}
