using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PAL (color palette) → YAML.</summary>
public sealed class PalToYamlLogic : ConversionPairLogicBase
{
    public override string From => "pal";
    public override string To => "yaml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PAL (color palette) to YAML";
}
