using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLS → OTS.</summary>
public sealed class XlsToOtsLogic : ConversionPairLogicBase
{
    public override string From => "xls";
    public override string To => "ots";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLS to OTS";
}
