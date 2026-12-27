using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → AC3.</summary>
public sealed class MxfToAc3Logic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to AC3";
}
