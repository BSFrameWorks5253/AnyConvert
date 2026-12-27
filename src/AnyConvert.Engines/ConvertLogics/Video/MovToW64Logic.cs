using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → W64.</summary>
public sealed class MovToW64Logic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to W64";
}
