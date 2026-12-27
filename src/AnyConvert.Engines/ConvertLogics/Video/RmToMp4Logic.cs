using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → MP4.</summary>
public sealed class RmToMp4Logic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to MP4";
}
