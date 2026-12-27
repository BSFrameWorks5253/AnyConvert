using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON → YAML.</summary>
public sealed class JsonToYamlLogic : ConversionPairLogicBase
{
    public override string From => "json";
    public override string To => "yaml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON to YAML";
}
