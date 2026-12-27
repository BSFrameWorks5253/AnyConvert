using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → MIDI.</summary>
public sealed class FlcToMidLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to MIDI";
}
