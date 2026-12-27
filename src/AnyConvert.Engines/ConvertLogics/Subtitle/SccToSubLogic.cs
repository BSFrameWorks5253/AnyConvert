using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SCC → MicroDVD.</summary>
public sealed class SccToSubLogic : ConversionPairLogicBase
{
    public override string From => "scc";
    public override string To => "sub";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SCC to MicroDVD";
}
