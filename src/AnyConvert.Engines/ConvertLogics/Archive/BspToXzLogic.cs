using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Source map (BSP) → XZ.</summary>
public sealed class BspToXzLogic : ConversionPairLogicBase
{
    public override string From => "bsp";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Source map (BSP) to XZ";
}
