using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for KRC → SRT.</summary>
public sealed class KrcToSrtLogic : ConversionPairLogicBase
{
    public override string From => "krc";
    public override string To => "srt";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "KRC to SRT";
}
