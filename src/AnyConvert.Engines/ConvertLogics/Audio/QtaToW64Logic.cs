using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → W64.</summary>
public sealed class QtaToW64Logic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to W64";
}
