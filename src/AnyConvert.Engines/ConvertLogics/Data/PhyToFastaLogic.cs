using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PHYLIP → FASTA.</summary>
public sealed class PhyToFastaLogic : ConversionPairLogicBase
{
    public override string From => "phy";
    public override string To => "fasta";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PHYLIP to FASTA";
}
