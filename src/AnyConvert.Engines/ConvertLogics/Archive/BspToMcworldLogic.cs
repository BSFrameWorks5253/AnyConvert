using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Source map (BSP) → Minecraft world.</summary>
public sealed class BspToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "bsp";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Source map (BSP) to Minecraft world";
}
