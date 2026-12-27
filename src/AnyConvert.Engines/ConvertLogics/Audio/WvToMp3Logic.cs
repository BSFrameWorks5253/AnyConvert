using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → MP3.</summary>
public sealed class WvToMp3Logic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to MP3";
}
