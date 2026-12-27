using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → W64.</summary>
public sealed class AuToW64Logic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to W64";
}
