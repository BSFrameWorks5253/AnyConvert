using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for LRC → WebVTT.</summary>
public sealed class LrcToVttLogic : ConversionPairLogicBase
{
    public override string From => "lrc";
    public override string To => "vtt";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "LRC to WebVTT";
}
