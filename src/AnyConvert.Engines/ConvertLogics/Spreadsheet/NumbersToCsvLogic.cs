using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for Numbers → CSV.</summary>
public sealed class NumbersToCsvLogic : ConversionPairLogicBase
{
    public override string From => "numbers";
    public override string To => "csv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "Numbers to CSV";
}
