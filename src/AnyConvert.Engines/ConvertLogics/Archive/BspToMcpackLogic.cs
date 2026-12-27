using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Source map (BSP) → Minecraft pack.</summary>
public sealed class BspToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "bsp";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Source map (BSP) to Minecraft pack";
}
