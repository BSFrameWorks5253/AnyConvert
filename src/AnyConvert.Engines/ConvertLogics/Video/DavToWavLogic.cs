using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → WAV.</summary>
public sealed class DavToWavLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "wav";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to WAV";
}
