using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → MIDI.</summary>
public sealed class AuToMidLogic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to MIDI";
}
