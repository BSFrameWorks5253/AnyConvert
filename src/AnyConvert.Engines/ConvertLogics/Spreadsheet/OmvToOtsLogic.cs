using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Spreadsheet;

/// <summary>Conversion logic script for OMV → OTS.</summary>
public sealed class OmvToOtsLogic : ConversionPairLogicBase
{
    public override string From => "omv";
    public override string To => "ots";
    public override FormatCategory Category => FormatCategory.Spreadsheet;
    public override string DisplayName => "OMV to OTS";
}
