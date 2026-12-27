using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MP4 → M2TS.</summary>
public sealed class Mp4ToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "mp4";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MP4 to M2TS";
}
