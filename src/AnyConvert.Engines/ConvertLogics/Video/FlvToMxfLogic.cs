using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → MXF.</summary>
public sealed class FlvToMxfLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to MXF";
}
