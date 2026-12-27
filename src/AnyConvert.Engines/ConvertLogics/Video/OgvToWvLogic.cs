using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → WavPack.</summary>
public sealed class OgvToWvLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to WavPack";
}
