using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSB → OTS.</summary>
public sealed class XlsbToOtsLogic : ConversionPairLogicBase
{
    public override string From => "xlsb";
    public override string To => "ots";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSB to OTS";
}
