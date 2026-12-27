using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for VSD → SVG.</summary>
public sealed class VsdToSvgLogic : ConversionPairLogicBase
{
    public override string From => "vsd";
    public override string To => "svg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "VSD to SVG";
}
