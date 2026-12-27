using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → WavPack.</summary>
public sealed class AiffToWvLogic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to WavPack";
}
