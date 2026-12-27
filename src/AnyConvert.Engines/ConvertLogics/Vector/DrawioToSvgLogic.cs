using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for draw.io diagram → SVG.</summary>
public sealed class DrawioToSvgLogic : ConversionPairLogicBase
{
    public override string From => "drawio";
    public override string To => "svg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "draw.io diagram to SVG";
}
