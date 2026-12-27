using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for Obsidian Canvas → SVGZ.</summary>
public sealed class CanvasToSvgzLogic : ConversionPairLogicBase
{
    public override string From => "canvas";
    public override string To => "svgz";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "Obsidian Canvas to SVGZ";
}
