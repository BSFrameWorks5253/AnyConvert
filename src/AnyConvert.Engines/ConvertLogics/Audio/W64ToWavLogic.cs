using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for W64 → WAV.</summary>
public sealed class W64ToWavLogic : ConversionPairLogicBase
{
    public override string From => "w64";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "W64 to WAV";
}
