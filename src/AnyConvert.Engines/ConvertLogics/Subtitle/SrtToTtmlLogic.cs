using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SRT → TTML.</summary>
public sealed class SrtToTtmlLogic : ConversionPairLogicBase
{
    public override string From => "srt";
    public override string To => "ttml";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SRT to TTML";
}
