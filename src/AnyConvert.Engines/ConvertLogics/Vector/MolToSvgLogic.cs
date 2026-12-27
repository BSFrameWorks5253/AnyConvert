using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for MOL → SVG.</summary>
public sealed class MolToSvgLogic : ConversionPairLogicBase
{
    public override string From => "mol";
    public override string To => "svg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "MOL to SVG";
}
