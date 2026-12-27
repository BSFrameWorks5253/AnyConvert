using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → 3GP.</summary>
public sealed class DavToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to 3GP";
}
