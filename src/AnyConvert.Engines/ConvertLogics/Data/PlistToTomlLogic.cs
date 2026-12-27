using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Property list → TOML.</summary>
public sealed class PlistToTomlLogic : ConversionPairLogicBase
{
    public override string From => "plist";
    public override string To => "toml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Property list to TOML";
}
