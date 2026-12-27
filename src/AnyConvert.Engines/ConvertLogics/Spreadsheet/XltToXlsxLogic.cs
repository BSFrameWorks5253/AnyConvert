using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLT → XLSX.</summary>
public sealed class XltToXlsxLogic : ConversionPairLogicBase
{
    public override string From => "xlt";
    public override string To => "xlsx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLT to XLSX";
}
