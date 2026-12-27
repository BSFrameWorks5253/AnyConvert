using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → W64.</summary>
public sealed class MxfToW64Logic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "w64";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to W64";
}
