using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GenBank → TOML.</summary>
public sealed class GbToTomlLogic : ConversionPairLogicBase
{
    public override string From => "gb";
    public override string To => "toml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GenBank to TOML";
}
