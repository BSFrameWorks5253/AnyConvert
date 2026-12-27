using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for WebVTT → TTML.</summary>
public sealed class VttToTtmlLogic : ConversionPairLogicBase
{
    public override string From => "vtt";
    public override string To => "ttml";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "WebVTT to TTML";
}
