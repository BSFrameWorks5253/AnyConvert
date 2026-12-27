using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → MIDI.</summary>
public sealed class CafToMidLogic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to MIDI";
}
