using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → MXF.</summary>
public sealed class WmvToMxfLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to MXF";
}
