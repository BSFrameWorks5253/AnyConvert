using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GenBank → YAML.</summary>
public sealed class GbToYamlLogic : ConversionPairLogicBase
{
    public override string From => "gb";
    public override string To => "yaml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GenBank to YAML";
}
