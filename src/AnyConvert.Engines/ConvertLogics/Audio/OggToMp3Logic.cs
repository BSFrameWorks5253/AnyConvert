using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → MP3.</summary>
public sealed class OggToMp3Logic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to MP3";
}
