using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → WavPack.</summary>
public sealed class WebaToWvLogic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to WavPack";
}
