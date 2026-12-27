using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → WavPack.</summary>
public sealed class MkaToWvLogic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to WavPack";
}
