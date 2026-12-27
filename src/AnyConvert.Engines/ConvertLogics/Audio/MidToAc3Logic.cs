using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → AC3.</summary>
public sealed class MidToAc3Logic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to AC3";
}
