using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → MIDI.</summary>
public sealed class VocToMidLogic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to MIDI";
}
