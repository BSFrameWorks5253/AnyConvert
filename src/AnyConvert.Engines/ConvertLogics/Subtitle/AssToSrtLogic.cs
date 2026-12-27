using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for ASS → SRT.</summary>
public sealed class AssToSrtLogic : ConversionPairLogicBase
{
    public override string From => "ass";
    public override string To => "srt";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "ASS to SRT";
}
