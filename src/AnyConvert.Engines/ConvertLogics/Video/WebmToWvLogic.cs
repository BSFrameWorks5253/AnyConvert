using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → WavPack.</summary>
public sealed class WebmToWvLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to WavPack";
}
