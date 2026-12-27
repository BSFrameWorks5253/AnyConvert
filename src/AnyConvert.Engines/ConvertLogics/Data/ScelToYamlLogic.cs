using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Sogou dictionary → YAML.</summary>
public sealed class ScelToYamlLogic : ConversionPairLogicBase
{
    public override string From => "scel";
    public override string To => "yaml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Sogou dictionary to YAML";
}
