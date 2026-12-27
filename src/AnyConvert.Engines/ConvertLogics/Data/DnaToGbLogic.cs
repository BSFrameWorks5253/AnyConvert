using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for SnapGene DNA → GenBank.</summary>
public sealed class DnaToGbLogic : ConversionPairLogicBase
{
    public override string From => "dna";
    public override string To => "gb";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "SnapGene DNA to GenBank";
}
