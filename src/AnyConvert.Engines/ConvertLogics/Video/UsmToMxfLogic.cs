using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → MXF.</summary>
public sealed class UsmToMxfLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to MXF";
}
