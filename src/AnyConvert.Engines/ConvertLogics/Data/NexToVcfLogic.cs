using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for NEXUS → vCard.</summary>
public sealed class NexToVcfLogic : ConversionPairLogicBase
{
    public override string From => "nex";
    public override string To => "vcf";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "NEXUS to vCard";
}
