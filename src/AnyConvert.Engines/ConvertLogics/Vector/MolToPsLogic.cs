using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for MOL → PS.</summary>
public sealed class MolToPsLogic : ConversionPairLogicBase
{
    public override string From => "mol";
    public override string To => "ps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "MOL to PS";
}
