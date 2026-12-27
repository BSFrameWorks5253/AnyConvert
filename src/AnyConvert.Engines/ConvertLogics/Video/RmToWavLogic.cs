using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → WAV.</summary>
public sealed class RmToWavLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to WAV";
}
