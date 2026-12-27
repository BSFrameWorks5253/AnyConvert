using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for MOL → PES.</summary>
public sealed class MolToPesLogic : ConversionPairLogicBase
{
    public override string From => "mol";
    public override string To => "pes";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "MOL to PES";
}
