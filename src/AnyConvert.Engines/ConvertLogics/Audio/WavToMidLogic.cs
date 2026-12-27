using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WAV → MIDI.</summary>
public sealed class WavToMidLogic : ConversionPairLogicBase
{
    public override string From => "wav";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WAV to MIDI";
}
