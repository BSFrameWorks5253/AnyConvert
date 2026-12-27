using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world → GZ.</summary>
public sealed class McworldToGzLogic : ConversionPairLogicBase
{
    public override string From => "mcworld";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world to GZ";
}
