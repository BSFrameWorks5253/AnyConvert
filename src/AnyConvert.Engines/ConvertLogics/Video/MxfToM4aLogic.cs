using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → M4A.</summary>
public sealed class MxfToM4aLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to M4A";
}
