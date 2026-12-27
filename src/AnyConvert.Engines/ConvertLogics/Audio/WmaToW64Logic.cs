using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → W64.</summary>
public sealed class WmaToW64Logic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to W64";
}
