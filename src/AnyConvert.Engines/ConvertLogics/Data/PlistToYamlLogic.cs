using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Property list → YAML.</summary>
public sealed class PlistToYamlLogic : ConversionPairLogicBase
{
    public override string From => "plist";
    public override string To => "yaml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Property list to YAML";
}
