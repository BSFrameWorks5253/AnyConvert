using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Source map (BSP) → ZIP.</summary>
public sealed class BspToZipLogic : ConversionPairLogicBase
{
    public override string From => "bsp";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Source map (BSP) to ZIP";
}
