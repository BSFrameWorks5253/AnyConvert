using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for YAML → GenBank.</summary>
public sealed class YamlToGbLogic : ConversionPairLogicBase
{
    public override string From => "yaml";
    public override string To => "gb";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "YAML to GenBank";
}
