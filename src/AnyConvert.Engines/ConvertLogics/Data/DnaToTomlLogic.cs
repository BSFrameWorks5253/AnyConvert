using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for SnapGene DNA → TOML.</summary>
public sealed class DnaToTomlLogic : ConversionPairLogicBase
{
    public override string From => "dna";
    public override string To => "toml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "SnapGene DNA to TOML";
}
