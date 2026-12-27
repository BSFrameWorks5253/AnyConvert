using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSX → XLTX.</summary>
public sealed class XlsxToXltxLogic : ConversionPairLogicBase
{
    public override string From => "xlsx";
    public override string To => "xltx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSX to XLTX";
}
