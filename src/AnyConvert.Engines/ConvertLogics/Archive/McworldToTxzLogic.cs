using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world → TAR.XZ.</summary>
public sealed class McworldToTxzLogic : ConversionPairLogicBase
{
    public override string From => "mcworld";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world to TAR.XZ";
}
