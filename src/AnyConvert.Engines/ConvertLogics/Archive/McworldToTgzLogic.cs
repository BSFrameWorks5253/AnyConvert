using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world → TAR.GZ.</summary>
public sealed class McworldToTgzLogic : ConversionPairLogicBase
{
    public override string From => "mcworld";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world to TAR.GZ";
}
