using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for SnapGene DNA → JSON.</summary>
public sealed class DnaToJsonLogic : ConversionPairLogicBase
{
    public override string From => "dna";
    public override string To => "json";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "SnapGene DNA to JSON";
}
