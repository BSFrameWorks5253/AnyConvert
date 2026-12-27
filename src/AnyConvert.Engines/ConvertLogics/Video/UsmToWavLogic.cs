using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → WAV.</summary>
public sealed class UsmToWavLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to WAV";
}
