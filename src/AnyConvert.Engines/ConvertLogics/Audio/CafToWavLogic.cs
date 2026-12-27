using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → WAV.</summary>
public sealed class CafToWavLogic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to WAV";
}
