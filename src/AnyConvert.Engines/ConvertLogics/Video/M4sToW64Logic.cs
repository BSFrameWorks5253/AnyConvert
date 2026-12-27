using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4S → W64.</summary>
public sealed class M4sToW64Logic : ConversionPairLogicBase
{
    public override string From => "m4s";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4S to W64";
}
