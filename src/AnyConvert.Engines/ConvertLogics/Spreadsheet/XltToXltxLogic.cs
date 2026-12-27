using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLT → XLTX.</summary>
public sealed class XltToXltxLogic : ConversionPairLogicBase
{
    public override string From => "xlt";
    public override string To => "xltx";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLT to XLTX";
}
