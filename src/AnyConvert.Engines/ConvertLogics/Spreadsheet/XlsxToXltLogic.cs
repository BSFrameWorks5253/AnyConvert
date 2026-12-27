using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSX → XLT.</summary>
public sealed class XlsxToXltLogic : ConversionPairLogicBase
{
    public override string From => "xlsx";
    public override string To => "xlt";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSX to XLT";
}
