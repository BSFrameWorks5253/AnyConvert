using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for Numbers → TSV.</summary>
public sealed class NumbersToTsvLogic : ConversionPairLogicBase
{
    public override string From => "numbers";
    public override string To => "tsv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "Numbers to TSV";
}
