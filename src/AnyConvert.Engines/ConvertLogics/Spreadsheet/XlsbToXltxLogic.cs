using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSB → XLTX.</summary>
public sealed class XlsbToXltxLogic : ConversionPairLogicBase
{
    public override string From => "xlsb";
    public override string To => "xltx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSB to XLTX";
}
