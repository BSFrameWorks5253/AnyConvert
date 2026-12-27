using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for FLAC → WavPack.</summary>
public sealed class FlacToWvLogic : ConversionPairLogicBase
{
    public override string From => "flac";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "FLAC to WavPack";
}
