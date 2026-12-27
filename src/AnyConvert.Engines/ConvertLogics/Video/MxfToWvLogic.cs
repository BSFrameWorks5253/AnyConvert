using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → WavPack.</summary>
public sealed class MxfToWvLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to WavPack";
}
