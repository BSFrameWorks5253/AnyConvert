using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4R → WAV.</summary>
public sealed class M4rToWavLogic : ConversionPairLogicBase
{
    public override string From => "m4r";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4R to WAV";
}
