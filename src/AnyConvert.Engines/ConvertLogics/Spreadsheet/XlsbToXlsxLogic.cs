using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSB → XLSX.</summary>
public sealed class XlsbToXlsxLogic : ConversionPairLogicBase
{
    public override string From => "xlsb";
    public override string To => "xlsx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSB to XLSX";
}
