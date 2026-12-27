using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for E-AC3 → WAV.</summary>
public sealed class Eac3ToWavLogic : ConversionPairLogicBase
{
    public override string From => "eac3";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "E-AC3 to WAV";
}
