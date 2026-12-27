using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLS → CSV.</summary>
public sealed class XlsToCsvLogic : ConversionPairLogicBase
{
    public override string From => "xls";
    public override string To => "csv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLS to CSV";
}
