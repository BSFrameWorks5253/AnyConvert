using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for YAML → vCard.</summary>
public sealed class YamlToVcfLogic : ConversionPairLogicBase
{
    public override string From => "yaml";
    public override string To => "vcf";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "YAML to vCard";
}
