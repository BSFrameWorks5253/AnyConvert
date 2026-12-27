using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for MOL → ODG.</summary>
public sealed class MolToOdgLogic : ConversionPairLogicBase
{
    public override string From => "mol";
    public override string To => "odg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "MOL to ODG";
}
