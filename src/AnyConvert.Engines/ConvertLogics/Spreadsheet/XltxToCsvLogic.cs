using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLTX → CSV.</summary>
public sealed class XltxToCsvLogic : ConversionPairLogicBase
{
    public override string From => "xltx";
    public override string To => "csv";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLTX to CSV";
}
