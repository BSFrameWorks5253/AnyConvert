using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SSA → SAMI.</summary>
public sealed class SsaToSmiLogic : ConversionPairLogicBase
{
    public override string From => "ssa";
    public override string To => "smi";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SSA to SAMI";
}
