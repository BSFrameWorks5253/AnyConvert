using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → WAV.</summary>
public sealed class FlvToWavLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to WAV";
}
