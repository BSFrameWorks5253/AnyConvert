using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for ASS → WebVTT.</summary>
public sealed class AssToVttLogic : ConversionPairLogicBase
{
    public override string From => "ass";
    public override string To => "vtt";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "ASS to WebVTT";
}
