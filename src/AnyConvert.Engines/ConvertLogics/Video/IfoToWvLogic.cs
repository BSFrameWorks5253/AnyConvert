using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → WavPack.</summary>
public sealed class IfoToWvLogic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to WavPack";
}
