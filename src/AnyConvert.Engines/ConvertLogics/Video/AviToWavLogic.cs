using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → WAV.</summary>
public sealed class AviToWavLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to WAV";
}
