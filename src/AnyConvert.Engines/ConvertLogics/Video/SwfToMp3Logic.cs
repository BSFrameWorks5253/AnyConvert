using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → MP3.</summary>
public sealed class SwfToMp3Logic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to MP3";
}
