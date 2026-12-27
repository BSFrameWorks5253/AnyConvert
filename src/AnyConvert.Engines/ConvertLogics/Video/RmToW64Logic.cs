using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → W64.</summary>
public sealed class RmToW64Logic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to W64";
}
