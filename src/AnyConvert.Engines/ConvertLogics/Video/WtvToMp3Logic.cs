using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → MP3.</summary>
public sealed class WtvToMp3Logic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to MP3";
}
