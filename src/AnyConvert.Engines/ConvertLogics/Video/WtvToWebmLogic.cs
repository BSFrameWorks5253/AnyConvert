using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → WEBM.</summary>
public sealed class WtvToWebmLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to WEBM";
}
