using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Source map (BSP) → Minecraft add-on.</summary>
public sealed class BspToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "bsp";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Source map (BSP) to Minecraft add-on";
}
