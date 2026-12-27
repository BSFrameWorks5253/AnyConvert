using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for SVG → SVGZ.</summary>
public sealed class SvgToSvgzLogic : ConversionPairLogicBase
{
    public override string From => "svg";
    public override string To => "svgz";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "SVG to SVGZ";
}
