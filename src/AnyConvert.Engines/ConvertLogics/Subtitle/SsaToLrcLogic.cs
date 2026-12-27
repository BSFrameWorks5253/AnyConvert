using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SSA → LRC.</summary>
public sealed class SsaToLrcLogic : ConversionPairLogicBase
{
    public override string From => "ssa";
    public override string To => "lrc";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SSA to LRC";
}
