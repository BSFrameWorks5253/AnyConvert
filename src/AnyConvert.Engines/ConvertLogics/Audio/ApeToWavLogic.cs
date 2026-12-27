using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → WAV.</summary>
public sealed class ApeToWavLogic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to WAV";
}
