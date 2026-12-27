using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → TS.</summary>
public sealed class MxfToTsLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to TS";
}
