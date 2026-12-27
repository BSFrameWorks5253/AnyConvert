using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON Lines → FASTA.</summary>
public sealed class JsonlToFastaLogic : ConversionPairLogicBase
{
    public override string From => "jsonl";
    public override string To => "fasta";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON Lines to FASTA";
}
