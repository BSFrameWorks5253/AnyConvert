using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for FASTA → GenBank.</summary>
public sealed class FastaToGbLogic : ConversionPairLogicBase
{
    public override string From => "fasta";
    public override string To => "gb";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "FASTA to GenBank";
}
