using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for TOML → GPL (GIMP palette).</summary>
public sealed class TomlToGplLogic : ConversionPairLogicBase
{
    public override string From => "toml";
    public override string To => "gpl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "TOML to GPL (GIMP palette)";
}
