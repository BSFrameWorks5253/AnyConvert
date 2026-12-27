using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → AU.</summary>
public sealed class MidToAuLogic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to AU";
}
