using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for YAML → ACT (Adobe Color Table).</summary>
public sealed class YamlToActLogic : ConversionPairLogicBase
{
    public override string From => "yaml";
    public override string To => "act";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "YAML to ACT (Adobe Color Table)";
}
