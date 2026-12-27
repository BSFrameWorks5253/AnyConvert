using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for MOL → DST.</summary>
public sealed class MolToDstLogic : ConversionPairLogicBase
{
    public override string From => "mol";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "MOL to DST";
}
