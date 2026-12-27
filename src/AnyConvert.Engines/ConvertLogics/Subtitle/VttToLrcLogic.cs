using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for WebVTT → LRC.</summary>
public sealed class VttToLrcLogic : ConversionPairLogicBase
{
    public override string From => "vtt";
    public override string To => "lrc";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "WebVTT to LRC";
}
