using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → TS.</summary>
public sealed class WmvToTsLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to TS";
}
