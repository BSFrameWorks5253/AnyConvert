using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for Blu-ray subtitles (SUP) → SAMI.</summary>
public sealed class SupToSmiLogic : ConversionPairLogicBase
{
    public override string From => "sup";
    public override string To => "smi";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "Blu-ray subtitles (SUP) to SAMI";
}
