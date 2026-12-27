using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSM → CSV.</summary>
public sealed class XlsmToCsvLogic : ConversionPairLogicBase
{
    public override string From => "xlsm";
    public override string To => "csv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSM to CSV";
}
