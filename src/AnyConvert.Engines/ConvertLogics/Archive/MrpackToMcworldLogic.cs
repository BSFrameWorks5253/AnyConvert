using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Modrinth modpack → Minecraft world.</summary>
public sealed class MrpackToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "mrpack";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Modrinth modpack to Minecraft world";
}
