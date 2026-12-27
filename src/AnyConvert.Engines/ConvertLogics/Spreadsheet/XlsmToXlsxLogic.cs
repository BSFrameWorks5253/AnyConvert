using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSM → XLSX.</summary>
public sealed class XlsmToXlsxLogic : ConversionPairLogicBase
{
    public override string From => "xlsm";
    public override string To => "xlsx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSM to XLSX";
}
