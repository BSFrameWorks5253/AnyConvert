using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → W64.</summary>
public sealed class ThreegpToW64Logic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to W64";
}
