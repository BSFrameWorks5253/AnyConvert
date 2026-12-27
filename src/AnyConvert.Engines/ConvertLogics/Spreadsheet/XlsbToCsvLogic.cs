using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSB → CSV.</summary>
public sealed class XlsbToCsvLogic : ConversionPairLogicBase
{
    public override string From => "xlsb";
    public override string To => "csv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSB to CSV";
}
