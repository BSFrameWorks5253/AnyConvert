using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PAL (color palette) → TOML.</summary>
public sealed class PalToTomlLogic : ConversionPairLogicBase
{
    public override string From => "pal";
    public override string To => "toml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PAL (color palette) to TOML";
}
