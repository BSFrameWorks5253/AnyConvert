using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → W64.</summary>
public sealed class IvfToW64Logic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to W64";
}
