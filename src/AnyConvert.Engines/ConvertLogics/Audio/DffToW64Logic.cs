using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → W64.</summary>
public sealed class DffToW64Logic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to W64";
}
