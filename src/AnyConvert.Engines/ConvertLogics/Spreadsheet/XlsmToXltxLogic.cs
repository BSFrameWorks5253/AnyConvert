using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSM → XLTX.</summary>
public sealed class XlsmToXltxLogic : ConversionPairLogicBase
{
    public override string From => "xlsm";
    public override string To => "xltx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSM to XLTX";
}
