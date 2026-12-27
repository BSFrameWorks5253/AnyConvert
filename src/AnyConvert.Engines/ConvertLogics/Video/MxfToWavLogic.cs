using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → WAV.</summary>
public sealed class MxfToWavLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to WAV";
}
