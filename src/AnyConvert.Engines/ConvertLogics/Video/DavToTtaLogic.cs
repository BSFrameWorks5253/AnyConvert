using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → TTA.</summary>
public sealed class DavToTtaLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to TTA";
}
