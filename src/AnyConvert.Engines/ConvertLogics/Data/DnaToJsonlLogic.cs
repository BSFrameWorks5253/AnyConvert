using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for SnapGene DNA → JSON Lines.</summary>
public sealed class DnaToJsonlLogic : ConversionPairLogicBase
{
    public override string From => "dna";
    public override string To => "jsonl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "SnapGene DNA to JSON Lines";
}
