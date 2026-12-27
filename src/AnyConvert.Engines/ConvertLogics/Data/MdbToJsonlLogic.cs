using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Access database (Jet 4) → JSON Lines.</summary>
public sealed class MdbToJsonlLogic : ConversionPairLogicBase
{
    public override string From => "mdb";
    public override string To => "jsonl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Access database (Jet 4) to JSON Lines";
}
