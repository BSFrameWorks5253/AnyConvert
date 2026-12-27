using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → AAC.</summary>
public sealed class MidToAacLogic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to AAC";
}
