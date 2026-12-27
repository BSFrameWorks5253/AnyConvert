using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → MIDI.</summary>
public sealed class MpcToMidLogic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to MIDI";
}
