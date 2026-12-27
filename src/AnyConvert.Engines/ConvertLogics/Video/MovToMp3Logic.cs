using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → MP3.</summary>
public sealed class MovToMp3Logic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to MP3";
}
