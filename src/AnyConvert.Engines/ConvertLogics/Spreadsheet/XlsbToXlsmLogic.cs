using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSB → XLSM.</summary>
public sealed class XlsbToXlsmLogic : ConversionPairLogicBase
{
    public override string From => "xlsb";
    public override string To => "xlsm";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSB to XLSM";
}
