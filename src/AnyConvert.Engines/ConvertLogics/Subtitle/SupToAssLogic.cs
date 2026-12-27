using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for Blu-ray subtitles (SUP) → ASS.</summary>
public sealed class SupToAssLogic : ConversionPairLogicBase
{
    public override string From => "sup";
    public override string To => "ass";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "Blu-ray subtitles (SUP) to ASS";
}
