using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SSA → SRT.</summary>
public sealed class SsaToSrtLogic : ConversionPairLogicBase
{
    public override string From => "ssa";
    public override string To => "srt";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SSA to SRT";
}
