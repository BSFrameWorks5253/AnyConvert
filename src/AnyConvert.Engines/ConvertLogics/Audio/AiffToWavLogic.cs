using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → WAV.</summary>
public sealed class AiffToWavLogic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to WAV";
}
