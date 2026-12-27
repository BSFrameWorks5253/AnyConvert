using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP2 → WAV.</summary>
public sealed class Mp2ToWavLogic : ConversionPairLogicBase
{
    public override string From => "mp2";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP2 to WAV";
}
