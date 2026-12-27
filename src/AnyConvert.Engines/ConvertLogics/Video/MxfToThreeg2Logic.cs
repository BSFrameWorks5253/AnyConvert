using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → 3G2.</summary>
public sealed class MxfToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to 3G2";
}
