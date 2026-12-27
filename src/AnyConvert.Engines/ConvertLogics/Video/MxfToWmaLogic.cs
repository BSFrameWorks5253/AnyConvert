using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → WMA.</summary>
public sealed class MxfToWmaLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to WMA";
}
