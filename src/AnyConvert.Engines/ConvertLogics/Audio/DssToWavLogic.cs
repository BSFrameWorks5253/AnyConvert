using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → WAV.</summary>
public sealed class DssToWavLogic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to WAV";
}
