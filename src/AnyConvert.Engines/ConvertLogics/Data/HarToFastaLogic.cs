using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for HAR → FASTA.</summary>
public sealed class HarToFastaLogic : ConversionPairLogicBase
{
    public override string From => "har";
    public override string To => "fasta";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "HAR to FASTA";
}
