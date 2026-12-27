using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → WavPack.</summary>
public sealed class DvToWvLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to WavPack";
}
