using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for RIS references → FASTA.</summary>
public sealed class RisToFastaLogic : ConversionPairLogicBase
{
    public override string From => "ris";
    public override string To => "fasta";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "RIS references to FASTA";
}
