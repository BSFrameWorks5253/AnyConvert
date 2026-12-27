using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for FASTA → YAML.</summary>
public sealed class FastaToYamlLogic : ConversionPairLogicBase
{
    public override string From => "fasta";
    public override string To => "yaml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "FASTA to YAML";
}
