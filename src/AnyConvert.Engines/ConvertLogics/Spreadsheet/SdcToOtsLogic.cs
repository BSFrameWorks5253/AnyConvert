using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for SDC → OTS.</summary>
public sealed class SdcToOtsLogic : ConversionPairLogicBase
{
    public override string From => "sdc";
    public override string To => "ots";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "SDC to OTS";
}
