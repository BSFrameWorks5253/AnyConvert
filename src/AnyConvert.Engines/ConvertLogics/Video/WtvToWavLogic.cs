using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → WAV.</summary>
public sealed class WtvToWavLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to WAV";
}
