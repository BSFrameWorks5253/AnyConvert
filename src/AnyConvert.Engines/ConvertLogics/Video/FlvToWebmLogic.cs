using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → WEBM.</summary>
public sealed class FlvToWebmLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to WEBM";
}
