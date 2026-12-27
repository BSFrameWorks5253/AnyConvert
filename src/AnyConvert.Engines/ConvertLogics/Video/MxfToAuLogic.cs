using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → AU.</summary>
public sealed class MxfToAuLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to AU";
}
