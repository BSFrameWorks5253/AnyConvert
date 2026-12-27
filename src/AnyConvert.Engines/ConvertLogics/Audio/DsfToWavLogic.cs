using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → WAV.</summary>
public sealed class DsfToWavLogic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to WAV";
}
