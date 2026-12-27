using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → TS.</summary>
public sealed class FlvToTsLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to TS";
}
