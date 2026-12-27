using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for XLSM → OTS.</summary>
public sealed class XlsmToOtsLogic : ConversionPairLogicBase
{
    public override string From => "xlsm";
    public override string To => "ots";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "XLSM to OTS";
}
