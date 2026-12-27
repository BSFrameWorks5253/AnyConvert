using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → W64.</summary>
public sealed class TtaToW64Logic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to W64";
}
