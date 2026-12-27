using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP3 → W64.</summary>
public sealed class Mp3ToW64Logic : ConversionPairLogicBase
{
    public override string From => "mp3";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP3 to W64";
}
