using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SSA → WebVTT.</summary>
public sealed class SsaToVttLogic : ConversionPairLogicBase
{
    public override string From => "ssa";
    public override string To => "vtt";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SSA to WebVTT";
}
