using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → MXF.</summary>
public sealed class DavToMxfLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to MXF";
}
