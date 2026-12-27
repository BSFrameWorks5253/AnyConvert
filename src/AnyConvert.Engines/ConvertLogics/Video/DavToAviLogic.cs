using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → AVI.</summary>
public sealed class DavToAviLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to AVI";
}
