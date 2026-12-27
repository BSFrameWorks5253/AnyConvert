using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → FLV.</summary>
public sealed class MxfToFlvLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to FLV";
}
