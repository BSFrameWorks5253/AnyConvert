using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for YAML → JSON Lines.</summary>
public sealed class YamlToJsonlLogic : ConversionPairLogicBase
{
    public override string From => "yaml";
    public override string To => "jsonl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "YAML to JSON Lines";
}
