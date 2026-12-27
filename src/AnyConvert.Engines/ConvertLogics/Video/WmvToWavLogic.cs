using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → WAV.</summary>
public sealed class WmvToWavLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to WAV";
}
