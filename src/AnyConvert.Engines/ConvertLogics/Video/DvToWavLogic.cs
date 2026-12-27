using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → WAV.</summary>
public sealed class DvToWavLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to WAV";
}
