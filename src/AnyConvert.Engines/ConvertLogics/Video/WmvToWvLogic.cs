using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → WavPack.</summary>
public sealed class WmvToWvLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to WavPack";
}
