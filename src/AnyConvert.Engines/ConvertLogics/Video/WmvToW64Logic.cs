using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → W64.</summary>
public sealed class WmvToW64Logic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to W64";
}
