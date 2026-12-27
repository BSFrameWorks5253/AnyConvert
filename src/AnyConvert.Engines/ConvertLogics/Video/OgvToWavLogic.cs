using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → WAV.</summary>
public sealed class OgvToWavLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to WAV";
}
