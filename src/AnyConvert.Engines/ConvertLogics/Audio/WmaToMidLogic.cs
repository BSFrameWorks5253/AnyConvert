using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → MIDI.</summary>
public sealed class WmaToMidLogic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to MIDI";
}
