using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → WAV.</summary>
public sealed class Aup4ToWavLogic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to WAV";
}
