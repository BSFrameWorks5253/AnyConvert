using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLTX → XLSM.</summary>
public sealed class XltxToXlsmLogic : ConversionPairLogicBase
{
    public override string From => "xltx";
    public override string To => "xlsm";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLTX to XLSM";
}
