using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → OPUS.</summary>
public sealed class DssToOpusLogic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to OPUS";
}
