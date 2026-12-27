using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → WavPack.</summary>
public sealed class DavToWvLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "wv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to WavPack";
}
