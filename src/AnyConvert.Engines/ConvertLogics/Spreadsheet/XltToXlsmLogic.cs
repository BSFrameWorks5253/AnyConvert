using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLT → XLSM.</summary>
public sealed class XltToXlsmLogic : ConversionPairLogicBase
{
    public override string From => "xlt";
    public override string To => "xlsm";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLT to XLSM";
}
