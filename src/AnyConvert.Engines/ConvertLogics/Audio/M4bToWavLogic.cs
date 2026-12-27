using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4B → WAV.</summary>
public sealed class M4bToWavLogic : ConversionPairLogicBase
{
    public override string From => "m4b";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4B to WAV";
}
