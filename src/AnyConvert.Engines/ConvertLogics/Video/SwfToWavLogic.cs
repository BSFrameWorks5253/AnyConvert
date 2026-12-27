using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → WAV.</summary>
public sealed class SwfToWavLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to WAV";
}
