using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → MP4.</summary>
public sealed class UsmToMp4Logic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to MP4";
}
