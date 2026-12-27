using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → MIDI.</summary>
public sealed class MkaToMidLogic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to MIDI";
}
