using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → W64.</summary>
public sealed class SwfToW64Logic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to W64";
}
