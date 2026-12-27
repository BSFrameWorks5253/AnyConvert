using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Source map (BSP) → GZ.</summary>
public sealed class BspToGzLogic : ConversionPairLogicBase
{
    public override string From => "bsp";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Source map (BSP) to GZ";
}
