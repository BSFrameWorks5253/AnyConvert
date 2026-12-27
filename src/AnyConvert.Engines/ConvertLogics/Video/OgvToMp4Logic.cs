using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → MP4.</summary>
public sealed class OgvToMp4Logic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to MP4";
}
