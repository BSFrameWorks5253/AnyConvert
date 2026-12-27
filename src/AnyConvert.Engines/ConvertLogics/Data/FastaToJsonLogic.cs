using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for FASTA → JSON.</summary>
public sealed class FastaToJsonLogic : ConversionPairLogicBase
{
    public override string From => "fasta";
    public override string To => "json";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "FASTA to JSON";
}
