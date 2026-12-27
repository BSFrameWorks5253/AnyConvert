using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → M2TS.</summary>
public sealed class MxfToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to M2TS";
}
