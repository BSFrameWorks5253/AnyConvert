using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → MP4.</summary>
public sealed class ThreegpToMp4Logic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to MP4";
}
