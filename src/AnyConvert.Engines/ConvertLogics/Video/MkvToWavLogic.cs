using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → WAV.</summary>
public sealed class MkvToWavLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to WAV";
}
