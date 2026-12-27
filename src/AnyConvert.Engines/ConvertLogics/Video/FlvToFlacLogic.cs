using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → FLAC.</summary>
public sealed class FlvToFlacLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to FLAC";
}
