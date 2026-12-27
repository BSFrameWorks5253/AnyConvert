using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for FASTA → JSON Lines.</summary>
public sealed class FastaToJsonlLogic : ConversionPairLogicBase
{
    public override string From => "fasta";
    public override string To => "jsonl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "FASTA to JSON Lines";
}
