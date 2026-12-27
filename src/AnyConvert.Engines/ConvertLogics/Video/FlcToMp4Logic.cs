using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → MP4.</summary>
public sealed class FlcToMp4Logic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to MP4";
}
