using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → WEBM.</summary>
public sealed class MxfToWebmLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to WEBM";
}
