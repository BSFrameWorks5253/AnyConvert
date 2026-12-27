using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for Blu-ray subtitles (SUP) → TTML.</summary>
public sealed class SupToTtmlLogic : ConversionPairLogicBase
{
    public override string From => "sup";
    public override string To => "ttml";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "Blu-ray subtitles (SUP) to TTML";
}
