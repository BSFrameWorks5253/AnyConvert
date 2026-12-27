using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → MIDI.</summary>
public sealed class DffToMidLogic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to MIDI";
}
