using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → WavPack.</summary>
public sealed class WtvToWvLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to WavPack";
}
