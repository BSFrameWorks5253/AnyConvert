using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → WavPack.</summary>
public sealed class MidToWvLogic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to WavPack";
}
