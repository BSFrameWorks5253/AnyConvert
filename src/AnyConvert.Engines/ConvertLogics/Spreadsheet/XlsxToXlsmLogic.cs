using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSX → XLSM.</summary>
public sealed class XlsxToXlsmLogic : ConversionPairLogicBase
{
    public override string From => "xlsx";
    public override string To => "xlsm";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSX to XLSM";
}
