using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for SVG → ODG.</summary>
public sealed class SvgToOdgLogic : ConversionPairLogicBase
{
    public override string From => "svg";
    public override string To => "odg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "SVG to ODG";
}
