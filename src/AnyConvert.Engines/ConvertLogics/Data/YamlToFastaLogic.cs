using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for YAML → FASTA.</summary>
public sealed class YamlToFastaLogic : ConversionPairLogicBase
{
    public override string From => "yaml";
    public override string To => "fasta";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "YAML to FASTA";
}
