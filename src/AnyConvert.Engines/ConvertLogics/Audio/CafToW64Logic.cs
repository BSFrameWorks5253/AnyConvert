using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → W64.</summary>
public sealed class CafToW64Logic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to W64";
}
