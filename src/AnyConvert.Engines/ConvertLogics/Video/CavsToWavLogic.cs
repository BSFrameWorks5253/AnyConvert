using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → WAV.</summary>
public sealed class CavsToWavLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to WAV";
}
