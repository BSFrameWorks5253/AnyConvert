using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Source map (BSP) → TAR.GZ.</summary>
public sealed class BspToTgzLogic : ConversionPairLogicBase
{
    public override string From => "bsp";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Source map (BSP) to TAR.GZ";
}
