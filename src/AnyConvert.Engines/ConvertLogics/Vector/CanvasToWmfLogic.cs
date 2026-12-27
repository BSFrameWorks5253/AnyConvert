using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for Obsidian Canvas → WMF.</summary>
public sealed class CanvasToWmfLogic : ConversionPairLogicBase
{
    public override string From => "canvas";
    public override string To => "wmf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "Obsidian Canvas to WMF";
}
