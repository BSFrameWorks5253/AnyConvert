using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SCC → ASS.</summary>
public sealed class SccToAssLogic : ConversionPairLogicBase
{
    public override string From => "scc";
    public override string To => "ass";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SCC to ASS";
}
