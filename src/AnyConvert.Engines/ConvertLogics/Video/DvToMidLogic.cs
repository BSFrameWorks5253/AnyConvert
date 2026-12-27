using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → MIDI.</summary>
public sealed class DvToMidLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to MIDI";
}
