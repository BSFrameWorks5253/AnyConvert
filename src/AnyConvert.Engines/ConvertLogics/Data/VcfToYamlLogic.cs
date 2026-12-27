using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for vCard → YAML.</summary>
public sealed class VcfToYamlLogic : ConversionPairLogicBase
{
    public override string From => "vcf";
    public override string To => "yaml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "vCard to YAML";
}
