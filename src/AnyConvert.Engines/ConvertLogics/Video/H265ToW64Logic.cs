using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.265 → W64.</summary>
public sealed class H265ToW64Logic : ConversionPairLogicBase
{
    public override string From => "h265";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.265 to W64";
}
