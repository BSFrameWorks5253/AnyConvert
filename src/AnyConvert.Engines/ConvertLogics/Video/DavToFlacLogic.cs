using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → FLAC.</summary>
public sealed class DavToFlacLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to FLAC";
}
