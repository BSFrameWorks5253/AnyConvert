using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → WavPack.</summary>
public sealed class OggToWvLogic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to WavPack";
}
