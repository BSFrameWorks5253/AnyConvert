using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for Obsidian Canvas → JEF.</summary>
public sealed class CanvasToJefLogic : ConversionPairLogicBase
{
    public override string From => "canvas";
    public override string To => "jef";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "Obsidian Canvas to JEF";
}
