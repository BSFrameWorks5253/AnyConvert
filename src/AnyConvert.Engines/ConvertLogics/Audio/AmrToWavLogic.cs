using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → WAV.</summary>
public sealed class AmrToWavLogic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to WAV";
}
