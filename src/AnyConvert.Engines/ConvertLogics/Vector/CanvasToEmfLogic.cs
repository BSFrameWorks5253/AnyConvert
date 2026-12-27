using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for Obsidian Canvas → EMF.</summary>
public sealed class CanvasToEmfLogic : ConversionPairLogicBase
{
    public override string From => "canvas";
    public override string To => "emf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "Obsidian Canvas to EMF";
}
