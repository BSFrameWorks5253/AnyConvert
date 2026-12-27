using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for SnapGene DNA → vCard.</summary>
public sealed class DnaToVcfLogic : ConversionPairLogicBase
{
    public override string From => "dna";
    public override string To => "vcf";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "SnapGene DNA to vCard";
}
