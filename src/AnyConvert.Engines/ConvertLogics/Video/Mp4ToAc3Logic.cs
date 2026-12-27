using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MP4 → AC3.</summary>
public sealed class Mp4ToAc3Logic : ConversionPairLogicBase
{
    public override string From => "mp4";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MP4 to AC3";
}
