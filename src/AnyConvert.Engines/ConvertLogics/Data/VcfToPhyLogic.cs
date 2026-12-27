using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for vCard → PHYLIP.</summary>
public sealed class VcfToPhyLogic : ConversionPairLogicBase
{
    public override string From => "vcf";
    public override string To => "phy";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "vCard to PHYLIP";
}
