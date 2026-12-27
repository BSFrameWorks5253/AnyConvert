using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for RIS references → TOML.</summary>
public sealed class RisToTomlLogic : ConversionPairLogicBase
{
    public override string From => "ris";
    public override string To => "toml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "RIS references to TOML";
}
