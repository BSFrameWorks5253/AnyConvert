using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → WAV.</summary>
public sealed class MkaToWavLogic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to WAV";
}
