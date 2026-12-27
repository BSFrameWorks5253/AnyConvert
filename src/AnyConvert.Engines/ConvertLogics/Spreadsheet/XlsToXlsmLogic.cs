using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLS → XLSM.</summary>
public sealed class XlsToXlsmLogic : ConversionPairLogicBase
{
    public override string From => "xls";
    public override string To => "xlsm";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLS to XLSM";
}
