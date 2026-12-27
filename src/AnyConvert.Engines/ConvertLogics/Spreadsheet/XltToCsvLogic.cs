using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLT → CSV.</summary>
public sealed class XltToCsvLogic : ConversionPairLogicBase
{
    public override string From => "xlt";
    public override string To => "csv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLT to CSV";
}
