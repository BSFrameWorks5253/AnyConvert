using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for MOL → WMF.</summary>
public sealed class MolToWmfLogic : ConversionPairLogicBase
{
    public override string From => "mol";
    public override string To => "wmf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "MOL to WMF";
}
