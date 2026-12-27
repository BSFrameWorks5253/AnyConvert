using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for draw.io diagram → SVGZ.</summary>
public sealed class DrawioToSvgzLogic : ConversionPairLogicBase
{
    public override string From => "drawio";
    public override string To => "svgz";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "draw.io diagram to SVGZ";
}
