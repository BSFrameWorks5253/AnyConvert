using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → M4R.</summary>
public sealed class DavToM4rLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to M4R";
}
