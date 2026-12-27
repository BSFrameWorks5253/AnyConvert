using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → MP4.</summary>
public sealed class SwfToMp4Logic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "mp4";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to MP4";
}
