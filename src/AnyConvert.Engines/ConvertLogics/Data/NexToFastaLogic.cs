using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for NEXUS → FASTA.</summary>
public sealed class NexToFastaLogic : ConversionPairLogicBase
{
    public override string From => "nex";
    public override string To => "fasta";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "NEXUS to FASTA";
}
