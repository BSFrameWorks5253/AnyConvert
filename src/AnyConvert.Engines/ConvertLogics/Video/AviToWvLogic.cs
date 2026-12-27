using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → WavPack.</summary>
public sealed class AviToWvLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to WavPack";
}
