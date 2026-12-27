using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for Obsidian Canvas → DST.</summary>
public sealed class CanvasToDstLogic : ConversionPairLogicBase
{
    public override string From => "canvas";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "Obsidian Canvas to DST";
}
