using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → DV.</summary>
public sealed class MxfToDvLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "dv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to DV";
}
