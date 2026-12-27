using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for YUV4MPEG2 → M2TS.</summary>
public sealed class Y4mToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "y4m";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "YUV4MPEG2 to M2TS";
}
