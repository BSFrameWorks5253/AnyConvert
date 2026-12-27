using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → TTA.</summary>
public sealed class MxfToTtaLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to TTA";
}
