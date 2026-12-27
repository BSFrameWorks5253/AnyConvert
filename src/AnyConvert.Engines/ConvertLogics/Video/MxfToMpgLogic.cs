using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → MPEG.</summary>
public sealed class MxfToMpgLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to MPEG";
}
