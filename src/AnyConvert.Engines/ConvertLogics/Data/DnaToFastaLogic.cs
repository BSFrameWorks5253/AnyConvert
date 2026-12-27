using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for SnapGene DNA → FASTA.</summary>
public sealed class DnaToFastaLogic : ConversionPairLogicBase
{
    public override string From => "dna";
    public override string To => "fasta";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "SnapGene DNA to FASTA";
}
