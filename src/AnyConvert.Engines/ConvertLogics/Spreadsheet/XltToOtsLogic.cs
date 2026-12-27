using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLT → OTS.</summary>
public sealed class XltToOtsLogic : ConversionPairLogicBase
{
    public override string From => "xlt";
    public override string To => "ots";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLT to OTS";
}
