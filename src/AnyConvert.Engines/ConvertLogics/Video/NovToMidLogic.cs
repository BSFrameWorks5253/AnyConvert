using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → MIDI.</summary>
public sealed class NovToMidLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to MIDI";
}
