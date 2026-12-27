using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.265 → MP4.</summary>
public sealed class H265ToMp4Logic : ConversionPairLogicBase
{
    public override string From => "h265";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.265 to MP4";
}
