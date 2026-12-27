using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for vCard → FASTA.</summary>
public sealed class VcfToFastaLogic : ConversionPairLogicBase
{
    public override string From => "vcf";
    public override string To => "fasta";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "vCard to FASTA";
}
