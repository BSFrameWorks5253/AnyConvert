using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GPL (GIMP palette) → FASTA.</summary>
public sealed class GplToFastaLogic : ConversionPairLogicBase
{
    public override string From => "gpl";
    public override string To => "fasta";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GPL (GIMP palette) to FASTA";
}
