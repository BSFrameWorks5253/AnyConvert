using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Source map (BSP) → TAR.XZ.</summary>
public sealed class BspToTxzLogic : ConversionPairLogicBase
{
    public override string From => "bsp";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Source map (BSP) to TAR.XZ";
}
