using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for W64 → WavPack.</summary>
public sealed class W64ToWvLogic : ConversionPairLogicBase
{
    public override string From => "w64";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "W64 to WavPack";
}
