using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → WavPack.</summary>
public sealed class WavToWvLogic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to WavPack";
}
