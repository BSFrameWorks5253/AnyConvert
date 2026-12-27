using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world → Modrinth modpack.</summary>
public sealed class McworldToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "mcworld";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world to Modrinth modpack";
}
