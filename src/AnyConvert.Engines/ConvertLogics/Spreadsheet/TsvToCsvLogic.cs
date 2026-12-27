using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for TSV → CSV.</summary>
public sealed class TsvToCsvLogic : ConversionPairLogicBase
{
    public override string From => "tsv";
    public override string To => "csv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "TSV to CSV";
}
