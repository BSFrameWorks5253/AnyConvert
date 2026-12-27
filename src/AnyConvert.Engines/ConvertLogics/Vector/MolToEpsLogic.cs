using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for MOL → EPS.</summary>
public sealed class MolToEpsLogic : ConversionPairLogicBase
{
    public override string From => "mol";
    public override string To => "eps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "MOL to EPS";
}
