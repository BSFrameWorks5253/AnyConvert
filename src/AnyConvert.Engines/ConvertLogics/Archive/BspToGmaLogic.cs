using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Source map (BSP) → Garry's Mod addon (GMA).</summary>
public sealed class BspToGmaLogic : ConversionPairLogicBase
{
    public override string From => "bsp";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Source map (BSP) to Garry's Mod addon (GMA)";
}
