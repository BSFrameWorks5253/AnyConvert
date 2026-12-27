using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → WAV.</summary>
public sealed class MpgToWavLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to WAV";
}
