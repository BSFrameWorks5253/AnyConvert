using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for Obsidian Canvas → ODG.</summary>
public sealed class CanvasToOdgLogic : ConversionPairLogicBase
{
    public override string From => "canvas";
    public override string To => "odg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "Obsidian Canvas to ODG";
}
