using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Source map (BSP) → 7Z.</summary>
public sealed class BspToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "bsp";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Source map (BSP) to 7Z";
}
