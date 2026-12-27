using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Access database (Jet 4) → TOML.</summary>
public sealed class MdbToTomlLogic : ConversionPairLogicBase
{
    public override string From => "mdb";
    public override string To => "toml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Access database (Jet 4) to TOML";
}
