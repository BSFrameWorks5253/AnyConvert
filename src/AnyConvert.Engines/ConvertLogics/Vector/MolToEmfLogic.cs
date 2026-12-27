using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for MOL → EMF.</summary>
public sealed class MolToEmfLogic : ConversionPairLogicBase
{
    public override string From => "mol";
    public override string To => "emf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "MOL to EMF";
}
