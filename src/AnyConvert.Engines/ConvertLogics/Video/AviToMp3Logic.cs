using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → MP3.</summary>
public sealed class AviToMp3Logic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to MP3";
}
