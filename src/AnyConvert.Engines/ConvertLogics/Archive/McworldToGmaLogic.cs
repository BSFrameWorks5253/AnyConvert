using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world → Garry's Mod addon (GMA).</summary>
public sealed class McworldToGmaLogic : ConversionPairLogicBase
{
    public override string From => "mcworld";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world to Garry's Mod addon (GMA)";
}
