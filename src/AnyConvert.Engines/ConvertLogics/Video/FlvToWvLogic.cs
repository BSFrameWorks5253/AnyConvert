using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → WavPack.</summary>
public sealed class FlvToWvLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to WavPack";
}
