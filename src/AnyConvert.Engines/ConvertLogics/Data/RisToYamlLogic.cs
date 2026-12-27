using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for RIS references → YAML.</summary>
public sealed class RisToYamlLogic : ConversionPairLogicBase
{
    public override string From => "ris";
    public override string To => "yaml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "RIS references to YAML";
}
