using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → MIDI.</summary>
public sealed class TakToMidLogic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to MIDI";
}
