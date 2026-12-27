using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → AAC.</summary>
public sealed class MxfToAacLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to AAC";
}
