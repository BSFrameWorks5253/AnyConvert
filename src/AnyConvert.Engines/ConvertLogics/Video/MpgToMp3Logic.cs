using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → MP3.</summary>
public sealed class MpgToMp3Logic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to MP3";
}
