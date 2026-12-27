using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → MIDI.</summary>
public sealed class OggToMidLogic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to MIDI";
}
