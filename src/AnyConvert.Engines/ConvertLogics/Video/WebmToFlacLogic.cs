using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → FLAC.</summary>
public sealed class WebmToFlacLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to FLAC";
}
