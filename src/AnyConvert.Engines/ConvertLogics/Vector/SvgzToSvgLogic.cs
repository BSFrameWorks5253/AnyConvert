using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for SVGZ → SVG.</summary>
public sealed class SvgzToSvgLogic : ConversionPairLogicBase
{
    public override string From => "svgz";
    public override string To => "svg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "SVGZ to SVG";
}
