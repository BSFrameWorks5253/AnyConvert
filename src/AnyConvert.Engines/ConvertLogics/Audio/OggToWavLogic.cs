using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → WAV.</summary>
public sealed class OggToWavLogic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to WAV";
}
