using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → MXF.</summary>
public sealed class WebmToMxfLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to MXF";
}
