using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for SnapGene DNA → ACT (Adobe Color Table).</summary>
public sealed class DnaToActLogic : ConversionPairLogicBase
{
    public override string From => "dna";
    public override string To => "act";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "SnapGene DNA to ACT (Adobe Color Table)";
}
