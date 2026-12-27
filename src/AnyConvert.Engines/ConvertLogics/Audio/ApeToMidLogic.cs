using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → MIDI.</summary>
public sealed class ApeToMidLogic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to MIDI";
}
