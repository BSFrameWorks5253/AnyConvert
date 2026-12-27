using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → MP3.</summary>
public sealed class WebmToMp3Logic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to MP3";
}
