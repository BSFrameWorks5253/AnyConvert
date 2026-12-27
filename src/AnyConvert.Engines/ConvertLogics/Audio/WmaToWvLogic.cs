using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → WavPack.</summary>
public sealed class WmaToWvLogic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to WavPack";
}
