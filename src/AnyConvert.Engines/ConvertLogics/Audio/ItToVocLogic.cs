using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for IT (Impulse Tracker module) → VOC.</summary>
public sealed class ItToVocLogic : ConversionPairLogicBase
{
    public override string From => "it";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "IT (Impulse Tracker module) to VOC";
}
