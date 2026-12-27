using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSB → XLS.</summary>
public sealed class XlsbToXlsLogic : ConversionPairLogicBase
{
    public override string From => "xlsb";
    public override string To => "xls";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSB to XLS";
}
