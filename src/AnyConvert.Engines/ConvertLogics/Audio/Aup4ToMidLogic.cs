using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → MIDI.</summary>
public sealed class Aup4ToMidLogic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to MIDI";
}
