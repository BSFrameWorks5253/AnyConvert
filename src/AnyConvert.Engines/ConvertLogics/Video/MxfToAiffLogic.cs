using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → AIFF.</summary>
public sealed class MxfToAiffLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to AIFF";
}
