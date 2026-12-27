using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP2 → WavPack.</summary>
public sealed class Mp2ToWvLogic : ConversionPairLogicBase
{
    public override string From => "mp2";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP2 to WavPack";
}
