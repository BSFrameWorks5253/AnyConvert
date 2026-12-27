using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for NEXUS → YAML.</summary>
public sealed class NexToYamlLogic : ConversionPairLogicBase
{
    public override string From => "nex";
    public override string To => "yaml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "NEXUS to YAML";
}
