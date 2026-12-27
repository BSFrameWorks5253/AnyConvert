using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → W64.</summary>
public sealed class BikToW64Logic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to W64";
}
