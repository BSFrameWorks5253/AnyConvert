using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Access database (Jet 4) → JSON.</summary>
public sealed class MdbToJsonLogic : ConversionPairLogicBase
{
    public override string From => "mdb";
    public override string To => "json";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Access database (Jet 4) to JSON";
}
