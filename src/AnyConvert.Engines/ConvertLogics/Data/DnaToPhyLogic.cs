using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for SnapGene DNA → PHYLIP.</summary>
public sealed class DnaToPhyLogic : ConversionPairLogicBase
{
    public override string From => "dna";
    public override string To => "phy";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "SnapGene DNA to PHYLIP";
}
