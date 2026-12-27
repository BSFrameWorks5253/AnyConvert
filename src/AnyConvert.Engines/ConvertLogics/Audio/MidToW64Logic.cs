using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → W64.</summary>
public sealed class MidToW64Logic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to W64";
}
