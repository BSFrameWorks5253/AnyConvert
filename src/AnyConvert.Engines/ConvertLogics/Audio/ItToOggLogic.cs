using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for IT (Impulse Tracker module) → OGG.</summary>
public sealed class ItToOggLogic : ConversionPairLogicBase
{
    public override string From => "it";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "IT (Impulse Tracker module) to OGG";
}
