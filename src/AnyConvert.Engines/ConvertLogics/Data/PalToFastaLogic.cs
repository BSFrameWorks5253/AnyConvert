using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PAL (color palette) → FASTA.</summary>
public sealed class PalToFastaLogic : ConversionPairLogicBase
{
    public override string From => "pal";
    public override string To => "fasta";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PAL (color palette) to FASTA";
}
