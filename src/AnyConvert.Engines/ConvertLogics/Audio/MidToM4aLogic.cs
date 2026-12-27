using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → M4A.</summary>
public sealed class MidToM4aLogic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to M4A";
}
