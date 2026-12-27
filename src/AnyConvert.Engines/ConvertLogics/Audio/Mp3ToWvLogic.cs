using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP3 → WavPack.</summary>
public sealed class Mp3ToWvLogic : ConversionPairLogicBase
{
    public override string From => "mp3";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP3 to WavPack";
}
