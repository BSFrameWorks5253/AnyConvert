using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for YAML → TOML.</summary>
public sealed class YamlToTomlLogic : ConversionPairLogicBase
{
    public override string From => "yaml";
    public override string To => "toml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "YAML to TOML";
}
