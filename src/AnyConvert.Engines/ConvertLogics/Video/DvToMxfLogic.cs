using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → MXF.</summary>
public sealed class DvToMxfLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to MXF";
}
