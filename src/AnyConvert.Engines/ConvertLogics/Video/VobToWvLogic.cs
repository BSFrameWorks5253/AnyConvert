using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → WavPack.</summary>
public sealed class VobToWvLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to WavPack";
}
