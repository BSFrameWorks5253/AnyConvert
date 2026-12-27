using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → OGV.</summary>
public sealed class MxfToOgvLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to OGV";
}
