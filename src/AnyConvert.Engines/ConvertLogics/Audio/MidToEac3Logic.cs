using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → E-AC3.</summary>
public sealed class MidToEac3Logic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to E-AC3";
}
