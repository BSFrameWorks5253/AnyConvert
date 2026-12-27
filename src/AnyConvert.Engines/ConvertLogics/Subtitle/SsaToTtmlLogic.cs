using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SSA → TTML.</summary>
public sealed class SsaToTtmlLogic : ConversionPairLogicBase
{
    public override string From => "ssa";
    public override string To => "ttml";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SSA to TTML";
}
