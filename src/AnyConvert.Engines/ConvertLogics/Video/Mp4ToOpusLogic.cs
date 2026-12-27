using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MP4 → OPUS.</summary>
public sealed class Mp4ToOpusLogic : ConversionPairLogicBase
{
    public override string From => "mp4";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MP4 to OPUS";
}
