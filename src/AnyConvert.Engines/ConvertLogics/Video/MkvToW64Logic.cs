using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → W64.</summary>
public sealed class MkvToW64Logic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to W64";
}
