using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → MXF.</summary>
public sealed class OgvToMxfLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to MXF";
}
