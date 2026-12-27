using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → MIDI.</summary>
public sealed class RmToMidLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to MIDI";
}
