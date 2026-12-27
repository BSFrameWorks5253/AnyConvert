using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → M2TS.</summary>
public sealed class WmvToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to M2TS";
}
