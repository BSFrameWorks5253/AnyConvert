using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for Obsidian Canvas → PES.</summary>
public sealed class CanvasToPesLogic : ConversionPairLogicBase
{
    public override string From => "canvas";
    public override string To => "pes";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "Obsidian Canvas to PES";
}
