using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → WEBM.</summary>
public sealed class AviToWebmLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to WEBM";
}
