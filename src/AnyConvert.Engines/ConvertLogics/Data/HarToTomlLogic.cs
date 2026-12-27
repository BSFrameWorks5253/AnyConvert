using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for HAR → TOML.</summary>
public sealed class HarToTomlLogic : ConversionPairLogicBase
{
    public override string From => "har";
    public override string To => "toml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "HAR to TOML";
}
