using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSM → XLT.</summary>
public sealed class XlsmToXltLogic : ConversionPairLogicBase
{
    public override string From => "xlsm";
    public override string To => "xlt";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSM to XLT";
}
