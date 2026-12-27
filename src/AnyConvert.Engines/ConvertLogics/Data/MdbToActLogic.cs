using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Access database (Jet 4) → ACT (Adobe Color Table).</summary>
public sealed class MdbToActLogic : ConversionPairLogicBase
{
    public override string From => "mdb";
    public override string To => "act";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Access database (Jet 4) to ACT (Adobe Color Table)";
}
