using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PHYLIP → vCard.</summary>
public sealed class PhyToVcfLogic : ConversionPairLogicBase
{
    public override string From => "phy";
    public override string To => "vcf";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PHYLIP to vCard";
}
