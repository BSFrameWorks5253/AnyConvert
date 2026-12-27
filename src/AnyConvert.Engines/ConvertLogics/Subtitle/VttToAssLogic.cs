using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for WebVTT → ASS.</summary>
public sealed class VttToAssLogic : ConversionPairLogicBase
{
    public override string From => "vtt";
    public override string To => "ass";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "WebVTT to ASS";
}
