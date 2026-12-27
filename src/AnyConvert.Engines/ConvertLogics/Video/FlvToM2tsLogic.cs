using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → M2TS.</summary>
public sealed class FlvToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to M2TS";
}
