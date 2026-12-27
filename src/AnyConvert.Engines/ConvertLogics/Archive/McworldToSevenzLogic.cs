using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world → 7Z.</summary>
public sealed class McworldToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "mcworld";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world to 7Z";
}
