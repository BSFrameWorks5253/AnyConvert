using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → WAV.</summary>
public sealed class WvToWavLogic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to WAV";
}
