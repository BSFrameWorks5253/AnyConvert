using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → W64.</summary>
public sealed class NovToW64Logic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to W64";
}
