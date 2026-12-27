using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → MP3.</summary>
public sealed class MkvToMp3Logic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to MP3";
}
