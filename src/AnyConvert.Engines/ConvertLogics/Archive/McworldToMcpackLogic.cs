using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world → Minecraft pack.</summary>
public sealed class McworldToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "mcworld";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world to Minecraft pack";
}
