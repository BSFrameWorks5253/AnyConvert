using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → WEBA.</summary>
public sealed class MxfToWebaLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to WEBA";
}
