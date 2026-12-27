using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → MIDI.</summary>
public sealed class SpxToMidLogic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to MIDI";
}
