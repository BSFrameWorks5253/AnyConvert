using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → MIDI.</summary>
public sealed class FlvToMidLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to MIDI";
}
