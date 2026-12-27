using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for YAML → NEXUS.</summary>
public sealed class YamlToNexLogic : ConversionPairLogicBase
{
    public override string From => "yaml";
    public override string To => "nex";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "YAML to NEXUS";
}
