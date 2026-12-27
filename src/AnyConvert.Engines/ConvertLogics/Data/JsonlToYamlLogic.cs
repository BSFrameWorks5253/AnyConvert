using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON Lines → YAML.</summary>
public sealed class JsonlToYamlLogic : ConversionPairLogicBase
{
    public override string From => "jsonl";
    public override string To => "yaml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON Lines to YAML";
}
