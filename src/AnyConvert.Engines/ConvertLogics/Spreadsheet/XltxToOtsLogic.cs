using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLTX → OTS.</summary>
public sealed class XltxToOtsLogic : ConversionPairLogicBase
{
    public override string From => "xltx";
    public override string To => "ots";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLTX to OTS";
}
