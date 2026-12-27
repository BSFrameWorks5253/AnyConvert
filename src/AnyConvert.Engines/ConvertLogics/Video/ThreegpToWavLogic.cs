using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → WAV.</summary>
public sealed class ThreegpToWavLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to WAV";
}
