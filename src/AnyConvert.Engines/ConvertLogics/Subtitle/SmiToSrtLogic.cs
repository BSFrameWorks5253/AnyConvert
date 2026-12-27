using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SAMI → SRT.</summary>
public sealed class SmiToSrtLogic : ConversionPairLogicBase
{
    public override string From => "smi";
    public override string To => "srt";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SAMI to SRT";
}
