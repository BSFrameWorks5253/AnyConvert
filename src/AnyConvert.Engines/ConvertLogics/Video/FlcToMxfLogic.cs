using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → MXF.</summary>
public sealed class FlcToMxfLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to MXF";
}
