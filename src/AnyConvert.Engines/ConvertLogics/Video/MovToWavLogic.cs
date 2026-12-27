using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → WAV.</summary>
public sealed class MovToWavLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to WAV";
}
