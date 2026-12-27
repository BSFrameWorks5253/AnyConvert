using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → OPUS.</summary>
public sealed class MxfToOpusLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to OPUS";
}
