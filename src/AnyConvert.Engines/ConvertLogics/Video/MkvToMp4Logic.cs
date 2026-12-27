using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → MP4.</summary>
public sealed class MkvToMp4Logic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to MP4";
}
