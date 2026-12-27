using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for YAML → JSON.</summary>
public sealed class YamlToJsonLogic : ConversionPairLogicBase
{
    public override string From => "yaml";
    public override string To => "json";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "YAML to JSON";
}
