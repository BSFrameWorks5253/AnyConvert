using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SSA → ASS.</summary>
public sealed class SsaToAssLogic : ConversionPairLogicBase
{
    public override string From => "ssa";
    public override string To => "ass";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SSA to ASS";
}
