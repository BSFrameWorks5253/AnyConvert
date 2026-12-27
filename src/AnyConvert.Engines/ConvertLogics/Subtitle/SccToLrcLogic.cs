using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SCC → LRC.</summary>
public sealed class SccToLrcLogic : ConversionPairLogicBase
{
    public override string From => "scc";
    public override string To => "lrc";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SCC to LRC";
}
