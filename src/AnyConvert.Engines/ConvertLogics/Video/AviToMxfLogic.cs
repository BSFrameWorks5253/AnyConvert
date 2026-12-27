using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → MXF.</summary>
public sealed class AviToMxfLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to MXF";
}
