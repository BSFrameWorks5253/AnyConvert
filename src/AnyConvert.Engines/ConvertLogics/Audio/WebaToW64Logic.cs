using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → W64.</summary>
public sealed class WebaToW64Logic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to W64";
}
