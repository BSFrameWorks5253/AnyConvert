using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → MIDI.</summary>
public sealed class UsmToMidLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to MIDI";
}
