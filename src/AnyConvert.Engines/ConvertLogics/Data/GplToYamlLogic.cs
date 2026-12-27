using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GPL (GIMP palette) → YAML.</summary>
public sealed class GplToYamlLogic : ConversionPairLogicBase
{
    public override string From => "gpl";
    public override string To => "yaml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GPL (GIMP palette) to YAML";
}
