using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → WAV.</summary>
public sealed class MpcToWavLogic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to WAV";
}
