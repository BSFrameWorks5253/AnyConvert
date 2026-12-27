using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AAC → WavPack.</summary>
public sealed class AacToWvLogic : ConversionPairLogicBase
{
    public override string From => "aac";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AAC to WavPack";
}
