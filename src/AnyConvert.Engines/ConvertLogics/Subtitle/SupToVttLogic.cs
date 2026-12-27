using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for Blu-ray subtitles (SUP) → WebVTT.</summary>
public sealed class SupToVttLogic : ConversionPairLogicBase
{
    public override string From => "sup";
    public override string To => "vtt";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "Blu-ray subtitles (SUP) to WebVTT";
}
