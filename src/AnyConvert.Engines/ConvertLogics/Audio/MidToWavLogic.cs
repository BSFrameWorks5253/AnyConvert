using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → WAV.</summary>
public sealed class MidToWavLogic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to WAV";
}
