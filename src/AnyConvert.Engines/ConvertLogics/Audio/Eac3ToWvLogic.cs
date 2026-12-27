using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for E-AC3 → WavPack.</summary>
public sealed class Eac3ToWvLogic : ConversionPairLogicBase
{
    public override string From => "eac3";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "E-AC3 to WavPack";
}
