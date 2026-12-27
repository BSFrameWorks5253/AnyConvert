using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLS → XLTX.</summary>
public sealed class XlsToXltxLogic : ConversionPairLogicBase
{
    public override string From => "xls";
    public override string To => "xltx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLS to XLTX";
}
