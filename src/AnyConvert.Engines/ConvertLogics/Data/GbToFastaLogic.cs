using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GenBank → FASTA.</summary>
public sealed class GbToFastaLogic : ConversionPairLogicBase
{
    public override string From => "gb";
    public override string To => "fasta";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GenBank to FASTA";
}
