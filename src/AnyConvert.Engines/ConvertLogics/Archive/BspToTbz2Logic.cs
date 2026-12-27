using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Source map (BSP) → TAR.BZ2.</summary>
public sealed class BspToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "bsp";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Source map (BSP) to TAR.BZ2";
}
