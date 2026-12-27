using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for IT (Impulse Tracker module) → WavPack.</summary>
public sealed class ItToWvLogic : ConversionPairLogicBase
{
    public override string From => "it";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "IT (Impulse Tracker module) to WavPack";
}
