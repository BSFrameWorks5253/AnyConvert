using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → MP2.</summary>
public sealed class MidToMp2Logic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to MP2";
}
