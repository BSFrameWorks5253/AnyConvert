using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for TTML → WebVTT.</summary>
public sealed class TtmlToVttLogic : ConversionPairLogicBase
{
    public override string From => "ttml";
    public override string To => "vtt";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "TTML to WebVTT";
}
