using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → WavPack.</summary>
public sealed class OpusToWvLogic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to WavPack";
}
