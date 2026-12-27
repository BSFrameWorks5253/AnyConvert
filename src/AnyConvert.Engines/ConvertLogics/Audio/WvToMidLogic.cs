using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WavPack → MIDI.</summary>
public sealed class WvToMidLogic : ConversionPairLogicBase
{
    public override string From => "wv";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WavPack to MIDI";
}
