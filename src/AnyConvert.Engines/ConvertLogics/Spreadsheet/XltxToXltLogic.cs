using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLTX → XLT.</summary>
public sealed class XltxToXltLogic : ConversionPairLogicBase
{
    public override string From => "xltx";
    public override string To => "xlt";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLTX to XLT";
}
