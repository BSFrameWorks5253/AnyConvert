using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → WavPack.</summary>
public sealed class CavsToWvLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to WavPack";
}
