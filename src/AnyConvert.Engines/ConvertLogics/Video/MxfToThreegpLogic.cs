using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → 3GP.</summary>
public sealed class MxfToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to 3GP";
}
