using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → OGG.</summary>
public sealed class MidToOggLogic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to OGG";
}
