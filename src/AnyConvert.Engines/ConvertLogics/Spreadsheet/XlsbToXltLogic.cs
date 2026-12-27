using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSB → XLT.</summary>
public sealed class XlsbToXltLogic : ConversionPairLogicBase
{
    public override string From => "xlsb";
    public override string To => "xlt";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSB to XLT";
}
