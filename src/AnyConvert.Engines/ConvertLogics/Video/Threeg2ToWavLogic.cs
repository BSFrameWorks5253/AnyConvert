using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3G2 → WAV.</summary>
public sealed class Threeg2ToWavLogic : ConversionPairLogicBase
{
    public override string From => "3g2";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3G2 to WAV";
}
