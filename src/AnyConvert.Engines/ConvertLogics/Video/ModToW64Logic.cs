using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → W64.</summary>
public sealed class ModToW64Logic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to W64";
}
