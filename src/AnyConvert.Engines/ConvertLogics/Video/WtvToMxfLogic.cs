using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → MXF.</summary>
public sealed class WtvToMxfLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to MXF";
}
