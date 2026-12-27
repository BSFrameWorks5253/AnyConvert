using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLS → XLT.</summary>
public sealed class XlsToXltLogic : ConversionPairLogicBase
{
    public override string From => "xls";
    public override string To => "xlt";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLS to XLT";
}
