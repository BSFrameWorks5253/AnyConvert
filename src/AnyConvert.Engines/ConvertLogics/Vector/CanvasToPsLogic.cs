using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for Obsidian Canvas → PS.</summary>
public sealed class CanvasToPsLogic : ConversionPairLogicBase
{
    public override string From => "canvas";
    public override string To => "ps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "Obsidian Canvas to PS";
}
