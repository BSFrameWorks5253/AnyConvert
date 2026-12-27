using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → WAV.</summary>
public sealed class FlcToWavLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to WAV";
}
