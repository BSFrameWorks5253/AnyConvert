using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → MIDI.</summary>
public sealed class WebaToMidLogic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to MIDI";
}
