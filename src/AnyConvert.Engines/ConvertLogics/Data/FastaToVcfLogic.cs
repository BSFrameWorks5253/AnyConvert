using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for FASTA → vCard.</summary>
public sealed class FastaToVcfLogic : ConversionPairLogicBase
{
    public override string From => "fasta";
    public override string To => "vcf";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "FASTA to vCard";
}
