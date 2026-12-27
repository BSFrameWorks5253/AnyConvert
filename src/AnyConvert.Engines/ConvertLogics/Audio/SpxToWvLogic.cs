using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → WavPack.</summary>
public sealed class SpxToWvLogic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to WavPack";
}
