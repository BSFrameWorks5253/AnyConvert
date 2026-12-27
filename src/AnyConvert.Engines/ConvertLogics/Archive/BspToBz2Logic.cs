using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Source map (BSP) → BZ2.</summary>
public sealed class BspToBz2Logic : ConversionPairLogicBase
{
    public override string From => "bsp";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Source map (BSP) to BZ2";
}
