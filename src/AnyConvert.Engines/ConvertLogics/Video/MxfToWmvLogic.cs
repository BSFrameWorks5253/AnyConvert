using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → WMV.</summary>
public sealed class MxfToWmvLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to WMV";
}
