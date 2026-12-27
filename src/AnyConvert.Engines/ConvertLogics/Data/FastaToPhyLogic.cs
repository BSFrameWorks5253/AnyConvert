using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for FASTA → PHYLIP.</summary>
public sealed class FastaToPhyLogic : ConversionPairLogicBase
{
    public override string From => "fasta";
    public override string To => "phy";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "FASTA to PHYLIP";
}
