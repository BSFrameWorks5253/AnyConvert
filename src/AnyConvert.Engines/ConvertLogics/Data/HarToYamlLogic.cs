using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for HAR → YAML.</summary>
public sealed class HarToYamlLogic : ConversionPairLogicBase
{
    public override string From => "har";
    public override string To => "yaml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "HAR to YAML";
}
