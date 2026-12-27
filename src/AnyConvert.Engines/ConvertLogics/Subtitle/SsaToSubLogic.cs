using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SSA → MicroDVD.</summary>
public sealed class SsaToSubLogic : ConversionPairLogicBase
{
    public override string From => "ssa";
    public override string To => "sub";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SSA to MicroDVD";
}
