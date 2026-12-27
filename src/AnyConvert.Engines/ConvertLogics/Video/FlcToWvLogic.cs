using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → WavPack.</summary>
public sealed class FlcToWvLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to WavPack";
}
