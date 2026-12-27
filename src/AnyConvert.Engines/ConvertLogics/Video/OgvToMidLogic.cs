using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → MIDI.</summary>
public sealed class OgvToMidLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to MIDI";
}
