using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → MP4.</summary>
public sealed class MovToMp4Logic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to MP4";
}
