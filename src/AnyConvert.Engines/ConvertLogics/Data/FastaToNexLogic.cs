using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for FASTA → NEXUS.</summary>
public sealed class FastaToNexLogic : ConversionPairLogicBase
{
    public override string From => "fasta";
    public override string To => "nex";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "FASTA to NEXUS";
}
