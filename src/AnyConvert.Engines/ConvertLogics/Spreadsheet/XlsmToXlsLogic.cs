using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSM → XLS.</summary>
public sealed class XlsmToXlsLogic : ConversionPairLogicBase
{
    public override string From => "xlsm";
    public override string To => "xls";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSM to XLS";
}
