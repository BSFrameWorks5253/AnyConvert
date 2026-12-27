using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PHYLIP → YAML.</summary>
public sealed class PhyToYamlLogic : ConversionPairLogicBase
{
    public override string From => "phy";
    public override string To => "yaml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PHYLIP to YAML";
}
