using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → WAV.</summary>
public sealed class VobToWavLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to WAV";
}
