using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → WAV.</summary>
public sealed class SpxToWavLogic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to WAV";
}
