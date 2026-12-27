using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MIDI → WMA.</summary>
public sealed class MidToWmaLogic : ConversionPairLogicBase
{
    public override string From => "mid";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MIDI to WMA";
}
