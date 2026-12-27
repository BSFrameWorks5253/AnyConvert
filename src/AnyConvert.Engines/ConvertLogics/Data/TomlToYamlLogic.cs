using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for TOML → YAML.</summary>
public sealed class TomlToYamlLogic : ConversionPairLogicBase
{
    public override string From => "toml";
    public override string To => "yaml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "TOML to YAML";
}
